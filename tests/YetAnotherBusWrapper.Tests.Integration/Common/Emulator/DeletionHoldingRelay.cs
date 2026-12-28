using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

public sealed class DeletionHoldingRelay : IAsyncDisposable
{
    private const int BufferSize = 64 * 1024;

    private readonly Task _acceptTask;
    private readonly ConcurrentQueue<Task> _connections = new();
    private readonly Uri _emulatorEndpoint;
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stopping = new();

    public DeletionHoldingRelay(string administrationConnectionString)
    {
        _emulatorEndpoint = ServiceBusConnectionStringProperties.Parse(administrationConnectionString).Endpoint;
        _listener.Start();
        AdministrationConnectionString = administrationConnectionString.Replace(
            _emulatorEndpoint.Authority,
            _listener.LocalEndpoint.ToString()
        );
        _acceptTask = AcceptConnectionsAsync(_stopping.Token);
    }

    public string AdministrationConnectionString { get; }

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
                using TcpClient emulator = new();
                await emulator.ConnectAsync(_emulatorEndpoint.Host, _emulatorEndpoint.Port, cancellationToken);
                await using NetworkStream emulatorStream = emulator.GetStream();
                await RelayAsync(clientStream, emulatorStream, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
        }
    }

    private static async Task RelayAsync(
        NetworkStream clientStream,
        NetworkStream emulatorStream,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource closing = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        Task toEmulator = RelayUntilDeletionAsync(clientStream, emulatorStream, closing.Token);
        Task toClient = emulatorStream.CopyToAsync(clientStream, closing.Token);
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

    private static async Task RelayUntilDeletionAsync(
        NetworkStream clientStream,
        NetworkStream emulatorStream,
        CancellationToken cancellationToken
    )
    {
        byte[] buffer = new byte[BufferSize];
        while (true)
        {
            int count = await clientStream.ReadAsync(buffer, cancellationToken);
            if (count == 0)
            {
                return;
            }

            if (buffer.AsSpan(0, count).StartsWith("DELETE "u8))
            {
                await clientStream.CopyToAsync(Stream.Null, cancellationToken);

                return;
            }

            await emulatorStream.WriteAsync(buffer.AsMemory(0, count), cancellationToken);
        }
    }

    private static bool IsConnectionClosed(Exception exception)
    {
        return exception is OperationCanceledException or IOException or SocketException;
    }
}
