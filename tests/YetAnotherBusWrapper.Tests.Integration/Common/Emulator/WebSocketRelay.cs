using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

public sealed class WebSocketRelay : IAsyncDisposable
{
    private const string AmqpSubProtocol = "amqp";
    private const int BufferSize = 64 * 1024;
    private const string HeaderEnd = "\r\n\r\n";
    private const int MaxHeaderLength = 16 * 1024;
    private const string WebSocketAcceptSuffix = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
    private const string WebSocketKeyHeader = "Sec-WebSocket-Key:";

    private readonly Task _acceptTask;
    private readonly ConcurrentQueue<Task> _connections = new();
    private readonly Uri _emulatorEndpoint;
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stopping = new();
    private long _responseDelayTicks;
    private int _webSocketCount;

    public WebSocketRelay(string emulatorConnectionString)
    {
        _emulatorEndpoint = ServiceBusConnectionStringProperties.Parse(emulatorConnectionString).Endpoint;
        _listener.Start();
        ConnectionString = emulatorConnectionString.Replace(
            _emulatorEndpoint.Authority,
            _listener.LocalEndpoint.ToString()
        );
        _acceptTask = AcceptConnectionsAsync(_stopping.Token);
    }

    public string ConnectionString { get; }

    public int WebSocketCount => Volatile.Read(ref _webSocketCount);

    public bool HasAcceptedWebSocket => WebSocketCount > 0;

    public async ValueTask DisposeAsync()
    {
        await _stopping.CancelAsync();
        try
        {
            await _acceptTask;
            await Task.WhenAll(_connections);
        }
        finally
        {
            _listener.Stop();
            _stopping.Dispose();
        }
    }

    public void DelayResponses(TimeSpan delay)
    {
        Volatile.Write(ref _responseDelayTicks, delay.Ticks);
    }

    private async Task AcceptConnectionsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _connections.Enqueue(RelayConnectionAsync(client, cancellationToken));
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task RelayConnectionAsync(TcpClient client, CancellationToken cancellationToken)
    {
        using (client)
        {
            try
            {
                await using NetworkStream clientStream = client.GetStream();
                using WebSocket webSocket = await AcceptWebSocketAsync(clientStream, cancellationToken);
                using TcpClient emulator = new();
                await emulator.ConnectAsync(_emulatorEndpoint.Host, _emulatorEndpoint.Port, cancellationToken);
                await using NetworkStream emulatorStream = emulator.GetStream();
                await RelayAsync(webSocket, emulatorStream, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
        }
    }

    [SuppressMessage(
        "Security",
        "CA5350:Do Not Use Weak Cryptographic Algorithms",
        Justification = "RFC 6455 requires SHA-1 for the Sec-WebSocket-Accept header."
    )]
    private async Task<WebSocket> AcceptWebSocketAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        string header = await ReadHeaderAsync(stream, cancellationToken);
        string keyLine = header.Split("\r\n")
                .FirstOrDefault(line => line.StartsWith(WebSocketKeyHeader, StringComparison.OrdinalIgnoreCase))
            ?? throw new IOException($"The WebSocket handshake has no {WebSocketKeyHeader} header. Received: {header}");
        string key = keyLine[WebSocketKeyHeader.Length..].Trim();
        string accept = Convert.ToBase64String(SHA1.HashData(Encoding.ASCII.GetBytes(key + WebSocketAcceptSuffix)));
        string response = "HTTP/1.1 101 Switching Protocols\r\n"
            + "Connection: Upgrade\r\n"
            + "Upgrade: websocket\r\n"
            + $"Sec-WebSocket-Accept: {accept}\r\n"
            + $"Sec-WebSocket-Protocol: {AmqpSubProtocol}{HeaderEnd}";
        await stream.WriteAsync(Encoding.ASCII.GetBytes(response), cancellationToken);
        Interlocked.Increment(ref _webSocketCount);

        return WebSocket.CreateFromStream(
            stream,
            new WebSocketCreationOptions { IsServer = true, SubProtocol = AmqpSubProtocol }
        );
    }

    private static async Task<string> ReadHeaderAsync(NetworkStream stream, CancellationToken cancellationToken)
    {
        StringBuilder header = new();
        byte[] buffer = new byte[1];
        while (header.Length < MaxHeaderLength)
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken);
            header.Append((char)buffer[0]);
            if (header.Length == "GET ".Length && header.ToString() != "GET ")
            {
                break;
            }

            if (buffer[0] == '\n' && header.ToString().EndsWith(HeaderEnd, StringComparison.Ordinal))
            {
                return header.ToString();
            }
        }

        throw new IOException($"The client did not send a WebSocket handshake. Received: {header}");
    }

    private async Task RelayAsync(
        WebSocket webSocket,
        NetworkStream emulatorStream,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource closing = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        Task toEmulator = RelayToEmulatorAsync(webSocket, emulatorStream, closing.Token);
        Task toClient = RelayToClientAsync(webSocket, emulatorStream, closing.Token);
        await Task.WhenAny(toEmulator, toClient);
        await closing.CancelAsync();
        try
        {
            await Task.WhenAll(toEmulator, toClient);
        }
        catch (Exception exception) when (IsConnectionClosed(exception))
        {
        }
    }

    private static async Task RelayToEmulatorAsync(
        WebSocket webSocket,
        NetworkStream emulatorStream,
        CancellationToken cancellationToken
    )
    {
        byte[] buffer = new byte[BufferSize];
        while (true)
        {
            ValueWebSocketReceiveResult received = await webSocket.ReceiveAsync(buffer.AsMemory(), cancellationToken);
            if (received.MessageType == WebSocketMessageType.Close)
            {
                return;
            }

            await emulatorStream.WriteAsync(buffer.AsMemory(0, received.Count), cancellationToken);
        }
    }

    private async Task RelayToClientAsync(
        WebSocket webSocket,
        NetworkStream emulatorStream,
        CancellationToken cancellationToken
    )
    {
        byte[] buffer = new byte[BufferSize];
        while (true)
        {
            int count = await emulatorStream.ReadAsync(buffer, cancellationToken);
            if (count == 0)
            {
                return;
            }

            await Task.Delay(TimeSpan.FromTicks(Volatile.Read(ref _responseDelayTicks)), cancellationToken);
            await webSocket.SendAsync(
                buffer.AsMemory(0, count),
                WebSocketMessageType.Binary,
                true,
                cancellationToken
            );
        }
    }

    private static bool IsConnectionClosed(Exception exception)
    {
        return exception is OperationCanceledException or IOException or SocketException or WebSocketException;
    }
}
