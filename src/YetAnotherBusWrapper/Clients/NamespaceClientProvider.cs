using System.Collections.Concurrent;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Clients;

internal sealed class NamespaceClientProvider : IDisposable, IAsyncDisposable
{
    private readonly ConcurrentDictionary<string, Lazy<ServiceBusAdministrationClient>> _administrationClients =
        new(StringComparer.Ordinal);

    private readonly ConcurrentDictionary<string, Lazy<ServiceBusClient>> _clients = new(StringComparer.Ordinal);
    private readonly EntityOptionsStore _optionsStore;

    public NamespaceClientProvider(EntityOptionsStore optionsStore)
    {
        _optionsStore = optionsStore;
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

    public ServiceBusClient GetClient(string namespaceName)
    {
        return _clients.GetOrAdd(
                namespaceName,
                name => new Lazy<ServiceBusClient>(() => CreateClient(name))
            )
            .Value;
    }

    public ServiceBusAdministrationClient GetAdministrationClient(string namespaceName)
    {
        return _administrationClients.GetOrAdd(
                namespaceName,
                name => new Lazy<ServiceBusAdministrationClient>(() => CreateAdministrationClient(name))
            )
            .Value;
    }

    private ServiceBusClient CreateClient(string namespaceName)
    {
        return ServiceBusClientFactory.CreateClient(_optionsStore.GetNamespace(namespaceName));
    }

    private ServiceBusAdministrationClient CreateAdministrationClient(string namespaceName)
    {
        return ServiceBusClientFactory.CreateAdministrationClient(_optionsStore.GetNamespace(namespaceName));
    }
}
