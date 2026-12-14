using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Connections;

internal abstract record ServiceBusConnection
{
    public abstract string Description { get; }

    public abstract ServiceBusClient CreateClient(ServiceBusClientOptions options);

    public abstract ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusAdministrationClientOptions options
    );

    public sealed override string ToString()
    {
        return GetType().Name;
    }
}
