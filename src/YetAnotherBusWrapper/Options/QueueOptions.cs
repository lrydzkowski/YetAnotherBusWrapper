using Azure.Core;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Options;

public sealed class QueueOptions
{
    public bool Enabled { get; set; } = true;

    public string? ConnectionString { get; set; }

    public string? AdministrationConnectionString { get; set; }

    public string? FullyQualifiedNamespace { get; set; }

    public TokenCredential? Credential { get; set; }

    public TokenCredential? AdministrationCredential { get; set; }

    public string? QueueName { get; set; }

    public bool UseInstanceSuffix { get; set; }

    public bool CreateOnStartup { get; set; }

    public bool DeleteOnShutdown { get; set; }

    public bool FailStartupOnProvisioningError { get; set; }

    public int MaxDeliveryCount { get; set; } = 10;

    public TimeSpan DuplicateDetectionWindow { get; set; }

    public bool BestEffort { get; set; }

    public HealthCheckKind HealthCheck { get; set; } = HealthCheckKind.Existence;

    public HealthStatus DisabledHealthStatus { get; set; } = HealthStatus.Degraded;

    public IMessageSerializer? MessageSerializer { get; set; }

    public ServiceBusTransportType TransportType { get; set; } = ServiceBusTransportType.AmqpTcp;

    public ClientRetryOptions ClientRetry { get; set; } = new();
}
