using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Connections;

internal abstract class ServiceBusConnection
{
    public abstract ServiceBusClient CreateClient(ServiceBusClientOptions options);

    public abstract ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusAdministrationClientOptions options
    );
}
