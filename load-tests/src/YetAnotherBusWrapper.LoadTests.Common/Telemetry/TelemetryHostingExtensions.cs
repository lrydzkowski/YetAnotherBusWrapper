using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using YetAnotherBusWrapper.LoadTests.Common.Consumers;

namespace YetAnotherBusWrapper.LoadTests.Common.Telemetry;

public static class TelemetryHostingExtensions
{
    private const string ConnectionStringKey = "APPLICATIONINSIGHTS_CONNECTION_STRING";
    private const string ServiceBusActivitySourceName = "Azure.Messaging.ServiceBus.*";
    private const string AzureSdkActivitySourceSwitchName = "Azure.Experimental.EnableActivitySource";
    private const float TraceSamplingRatio = 0.1f;

    private static readonly string[] MeterNames =
    [
        "System.Runtime",
        "Microsoft.AspNetCore.Hosting",
        "Microsoft.AspNetCore.Server.Kestrel",
        ReceivedMessageRecorder.MeterName
    ];

    public static IHostApplicationBuilder AddTelemetry(this IHostApplicationBuilder builder, string cloudRoleName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cloudRoleName);
        string? connectionString = builder.Configuration[ConnectionStringKey];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return builder;
        }

        AppContext.SetSwitch(AzureSdkActivitySourceSwitchName, true);
        builder.Logging.AddFilter<OpenTelemetryLoggerProvider>(category: null, LogLevel.Warning);
        builder.Services.AddOpenTelemetry()
            .UseAzureMonitor(options => ConfigureAzureMonitor(options, connectionString))
            .ConfigureResource(
                resource => resource.AddService(cloudRoleName, autoGenerateServiceInstanceId: false)
            )
            .WithMetrics(metrics => metrics.AddMeter(MeterNames))
            .WithTracing(tracing => tracing.AddSource(ServiceBusActivitySourceName));

        return builder;
    }

    private static void ConfigureAzureMonitor(AzureMonitorOptions options, string connectionString)
    {
        options.ConnectionString = connectionString;
        options.Credential = new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned);
        options.SamplingRatio = TraceSamplingRatio;
        options.TracesPerSecond = null;
        options.EnableTraceBasedLogsSampler = false;
    }
}
