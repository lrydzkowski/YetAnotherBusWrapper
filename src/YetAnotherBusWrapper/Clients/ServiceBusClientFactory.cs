using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Clients;

internal static class ServiceBusClientFactory
{
    public static ServiceBusClient CreateClient(NamespaceOptions options)
    {
        EnsureMainConnectionIsSet(options);
        ServiceBusClientOptions clientOptions = BuildClientOptions(options);
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return new ServiceBusClient(options.ConnectionString, clientOptions);
        }

        return new ServiceBusClient(options.FullyQualifiedNamespace, options.Credential, clientOptions);
    }

    public static ServiceBusAdministrationClient CreateAdministrationClient(NamespaceOptions options)
    {
        EnsureMainConnectionIsSet(options);
        ServiceBusAdministrationClientOptions clientOptions = BuildAdministrationClientOptions(options.ClientRetry);
        if (!string.IsNullOrWhiteSpace(options.AdministrationConnectionString))
        {
            return new ServiceBusAdministrationClient(options.AdministrationConnectionString, clientOptions);
        }

        if (!string.IsNullOrWhiteSpace(options.FullyQualifiedNamespace)
            && options.AdministrationCredential is not null)
        {
            return new ServiceBusAdministrationClient(
                options.FullyQualifiedNamespace,
                options.AdministrationCredential,
                clientOptions
            );
        }

        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return new ServiceBusAdministrationClient(options.ConnectionString, clientOptions);
        }

        return new ServiceBusAdministrationClient(options.FullyQualifiedNamespace, options.Credential, clientOptions);
    }

    private static void EnsureMainConnectionIsSet(NamespaceOptions options)
    {
        bool hasConnectionString = !string.IsNullOrWhiteSpace(options.ConnectionString);
        bool hasCredential = !string.IsNullOrWhiteSpace(options.FullyQualifiedNamespace)
            && options.Credential is not null;
        if (hasConnectionString || hasCredential)
        {
            return;
        }

        throw new InvalidOperationException(
            "Namespace options set neither ConnectionString nor FullyQualifiedNamespace with Credential. "
            + "Options validation should have rejected them."
        );
    }

    private static ServiceBusClientOptions BuildClientOptions(NamespaceOptions options)
    {
        return new ServiceBusClientOptions
        {
            TransportType = options.TransportType,
            RetryOptions = new ServiceBusRetryOptions
            {
                MaxRetries = options.ClientRetry.MaxRetries,
                TryTimeout = options.ClientRetry.TryTimeout,
                MaxDelay = options.ClientRetry.MaxDelay
            }
        };
    }

    private static ServiceBusAdministrationClientOptions BuildAdministrationClientOptions(
        ClientRetryOptions retryOptions
    )
    {
        return new ServiceBusAdministrationClientOptions
        {
            Retry =
            {
                MaxRetries = retryOptions.MaxRetries,
                NetworkTimeout = retryOptions.TryTimeout,
                MaxDelay = retryOptions.MaxDelay
            }
        };
    }
}
