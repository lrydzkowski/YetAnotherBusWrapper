using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Connections;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Clients;

internal static class ServiceBusClientFactory
{
    public static ServiceBusClient CreateClient(
        ServiceBusConnection connection,
        ClientRetryOptions retryOptions,
        ServiceBusTransportType transportType
    )
    {
        ServiceBusClientOptions options = new()
        {
            TransportType = transportType,
            RetryOptions = new ServiceBusRetryOptions
            {
                MaxRetries = retryOptions.MaxRetries,
                TryTimeout = retryOptions.TryTimeout,
                MaxDelay = retryOptions.MaxDelay
            }
        };

        return connection.CreateClient(options);
    }

    public static ServiceBusAdministrationClient CreateAdministrationClient(
        ServiceBusConnection connection,
        ClientRetryOptions retryOptions
    )
    {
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
