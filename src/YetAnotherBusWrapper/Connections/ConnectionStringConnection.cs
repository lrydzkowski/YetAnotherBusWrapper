using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Connections;

internal sealed record ConnectionStringConnection(string ConnectionString) : ServiceBusConnection
{
    public override string Description => "connection string";

    public override ServiceBusClient CreateClient(ServiceBusClientOptions options)
    {
        return new ServiceBusClient(ConnectionString, options);
    }

    public override ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusAdministrationClientOptions options
    )
    {
        return new ServiceBusAdministrationClient(ConnectionString, options);
    }
}
