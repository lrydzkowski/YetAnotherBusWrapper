using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Options;

public sealed class TopicOptions
{
    public bool Enabled { get; set; } = true;

    public string? TopicName { get; set; }

    public bool UseInstanceSuffix { get; set; }

    public bool? CreateOnStartup { get; set; }

    public bool DeleteOnShutdown { get; set; }

    public bool? FailStartupOnProvisioningError { get; set; }

    public TimeSpan DuplicateDetectionWindow { get; set; }

    public bool BestEffort { get; set; }

    public bool HealthCheckEnabled { get; set; } = true;

    public HealthStatus DisabledHealthStatus { get; set; } = HealthStatus.Degraded;

    public IMessageSerializer? MessageSerializer { get; set; }
}
