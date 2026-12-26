using Azure.Core;
using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Options;

public sealed class NamespaceOptions
{
    public string? ConnectionString { get; set; }

    public string? AdministrationConnectionString { get; set; }

    public string? FullyQualifiedNamespace { get; set; }

    public TokenCredential? Credential { get; set; }

    public TokenCredential? AdministrationCredential { get; set; }

    public bool CreateOnStartup { get; set; }

    public bool FailStartupOnProvisioningError { get; set; }

    public ServiceBusTransportType TransportType { get; set; } = ServiceBusTransportType.AmqpTcp;

    public ClientRetryOptions ClientRetry { get; set; } = new();
}
