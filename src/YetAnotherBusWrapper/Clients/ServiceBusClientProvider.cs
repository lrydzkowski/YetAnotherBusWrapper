#region

using System.Collections.Concurrent;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Connections;
using YetAnotherBusWrapper.Options;

#endregion

namespace YetAnotherBusWrapper.Clients;

internal sealed class ServiceBusClientProvider : IDisposable, IAsyncDisposable
{
    private readonly ConcurrentDictionary<ServiceBusConnection, Lazy<ServiceBusAdministrationClient>>
        _administrationClients = new();

    private readonly ConcurrentDictionary<ServiceBusConnection, Lazy<ServiceBusClient>> _clients = new();

    private readonly ClientRetryOptionsValidator _retryOptionsValidator;

    public ServiceBusClientProvider(ClientRetryOptionsValidator retryOptionsValidator)
    {
        _retryOptionsValidator = retryOptionsValidator;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (Lazy<ServiceBusClient> client in _clients.Values.Where(client => client.IsValueCreated))
        {
            await client.Value.DisposeAsync();
        }

        _clients.Clear();
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    public ServiceBusClient GetClient(ServiceBusConnection connection, ClientRetryOptions retryOptions)
    {
        return _clients.GetOrAdd(
                connection,
                key => new Lazy<ServiceBusClient>(() => CreateClient(key, retryOptions))
            )
            .Value;
    }

    public ServiceBusAdministrationClient GetAdministrationClient(
        ServiceBusConnection connection,
        ClientRetryOptions retryOptions
    )
    {
        return _administrationClients.GetOrAdd(
                connection,
                key => new Lazy<ServiceBusAdministrationClient>(() => CreateAdministrationClient(key, retryOptions))
            )
            .Value;
    }

    private ServiceBusClient CreateClient(ServiceBusConnection connection, ClientRetryOptions retryOptions)
    {
        _retryOptionsValidator.EnsureConsistentRetryOptions();
        ServiceBusClientOptions options = new()
        {
            RetryOptions = new ServiceBusRetryOptions
            {
                MaxRetries = retryOptions.MaxRetries,
                TryTimeout = retryOptions.TryTimeout,
                MaxDelay = retryOptions.MaxDelay
            }
        };

        return connection.CreateClient(options);
    }

    private ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusConnection connection,
        ClientRetryOptions retryOptions
    )
    {
        _retryOptionsValidator.EnsureConsistentRetryOptions();
        ServiceBusAdministrationClientOptions options = new()
        {
            Retry =
            {
                MaxRetries = retryOptions.MaxRetries,
                NetworkTimeout = retryOptions.TryTimeout,
                MaxDelay = retryOptions.MaxDelay
            }
        };

        return connection.CreateAdministrationClient(options);
    }
}
