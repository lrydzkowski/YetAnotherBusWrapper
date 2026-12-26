using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;

namespace YetAnotherBusWrapper.Connections;

internal sealed class ConnectionStringConnection : ServiceBusConnection
{
    private readonly string _connectionString;

    public ConnectionStringConnection(string connectionString)
    {
        _connectionString = connectionString;
    }

    public override ServiceBusClient CreateClient(ServiceBusClientOptions options)
    {
        return new ServiceBusClient(_connectionString, options);
    }

    public override ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusAdministrationClientOptions options
    )
    {
        return new ServiceBusAdministrationClient(_connectionString, options);
    }
}
