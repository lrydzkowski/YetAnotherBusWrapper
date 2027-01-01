using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

public sealed class AdministrationEndpointStub : IAsyncDisposable
{
    private readonly Task _acceptTask;
    private readonly ConcurrentQueue<Task> _connections = new();
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly SemaphoreSlim _receivedRequests = new(0);
    private readonly ConcurrentQueue<string> _requests = new();
    private readonly CancellationTokenSource _stopping = new();

    public AdministrationEndpointStub()
    {
        _listener.Start();
        ConnectionString = $"Endpoint=sb://{_listener.LocalEndpoint};SharedAccessKeyName=name;SharedAccessKey=key;"
            + "UseDevelopmentEmulator=true";
        _acceptTask = AcceptConnectionsAsync(_stopping.Token);
    }

    public string ConnectionString { get; }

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
            _receivedRequests.Dispose();
        }
    }

    public List<string> GetRequests()
    {
        return _requests.ToList();
    }

    public async Task WaitForRequestsAsync(int count, CancellationToken cancellationToken)
    {
        for (int index = 0; index < count; index++)
        {
            await _receivedRequests.WaitAsync(cancellationToken);
        }
    }

    private async Task AcceptConnectionsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _connections.Enqueue(HandleConnectionAsync(client, cancellationToken));
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task HandleConnectionAsync(TcpClient client, CancellationToken cancellationToken)
    {
        using (client)
        {
            try
            {
                await using NetworkStream stream = client.GetStream();
                using StreamReader reader = new(stream, Encoding.ASCII);
                while (await ReadRequestAsync(reader, cancellationToken) is { } request)
                {
                    _requests.Enqueue(request);
                    _receivedRequests.Release();
                }
            }
            catch (Exception exception) when (IsConnectionClosed(exception))
            {
            }
        }
    }

    private static async Task<string?> ReadRequestAsync(StreamReader reader, CancellationToken cancellationToken)
    {
        string? requestLine = await reader.ReadLineAsync(cancellationToken);
        string? headerLine = requestLine;
        while (!string.IsNullOrEmpty(headerLine))
        {
            headerLine = await reader.ReadLineAsync(cancellationToken);
        }

        if (requestLine is null || headerLine is null)
        {
            return null;
        }

        string[] requestParts = requestLine.Split(' ', '?');

        return $"{requestParts[0]} {requestParts[1]}";
    }

    private static bool IsConnectionClosed(Exception exception)
    {
        return exception is OperationCanceledException or IOException or SocketException;
    }
}
