using System.Globalization;
using System.Text.RegularExpressions;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks;

[Collection(EmulatorTestCollection1.CollectionName)]
public partial class HealthChecksTests
{
    private const string Feature = "health-checks";
    private const string HealthCheckServiceLogger = "DefaultHealthCheckService";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public HealthChecksTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubLinesWithReplace(
            line =>
            {
                line = TrackingIdRegex().Replace(line, "TrackingId:{Scrubbed}");
                line = TimestampRegex().Replace(line, "Timestamp:{Scrubbed}");

                return line;
            }
        );
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [GeneratedRegex(@"TrackingId:[^,\s]+")]
    private static partial Regex TrackingIdRegex();

    [GeneratedRegex(@"Timestamp:[^\s)]+")]
    private static partial Regex TimestampRegex();

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task HealthChecks_ShouldReportStateOfEachEntity(IHealthChecksTestCase testCase)
    {
        HealthChecksTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<HealthChecksTestResult> RunAsync(
        IHealthChecksTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await PrepareEntitiesAsync(testCase, scope, cancellationToken);

        HealthStatus? overallStatus = null;
        List<HealthCheckEntryDto> entries = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope);
            HealthReport report = await host.Services.GetRequiredService<HealthCheckService>()
                .CheckHealthAsync(cancellationToken);
            overallStatus = report.Status;
            entries = report.Entries.OrderBy(entry => entry.Key, StringComparer.Ordinal)
                .Select(entry => HealthCheckEntryDto.From(entry.Key, entry.Value))
                .ToList();
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new HealthChecksTestResult(
            testCase.TestCaseId,
            overallStatus,
            entries,
            scope.Logs.GetLogs().Where(log => log.Logger != HealthCheckServiceLogger).ToList(),
            thrownException
        );
    }

    private static async Task PrepareEntitiesAsync(
        IHealthChecksTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        foreach (ExistingQueue queue in testCase.ExistingQueues)
        {
            await scope.Inspector.CreateQueueAsync(
                new CreateQueueOptions(scope.GetQueueName(queue.LogicalName))
                {
                    RequiresSession = queue.RequiresSession
                },
                cancellationToken
            );
        }

        foreach (string topicLogicalName in testCase.ExistingTopics)
        {
            await scope.CreateTopicAsync(topicLogicalName, cancellationToken);
        }

        foreach (ExistingSubscription subscription in testCase.ExistingSubscriptions)
        {
            await scope.Inspector.CreateSubscriptionAsync(
                new CreateSubscriptionOptions(scope.GetTopicName(subscription.TopicLogicalName), subscription.Name)
                {
                    RequiresSession = subscription.RequiresSession
                },
                cancellationToken
            );
        }
    }

    private static IHost BuildHost(IHealthChecksTestCase testCase, TestCaseScope scope)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(new DeliveryRecorder<ReportGenerated>());
                services.AddKeyedSingleton(BillingConsumer.RecorderKey, new DeliveryRecorder<OrderPlaced>());
                services.AddKeyedSingleton(ShippingConsumer.RecorderKey, new DeliveryRecorder<OrderPlaced>());
                services.AddHealthChecks().AddYetAnotherBusWrapper();
                if (!testCase.RegistersBus)
                {
                    return;
                }

                services.AddYetAnotherBusWrapper(builder => RegisterEntities(builder, testCase, scope));
            }
        );
    }

    private static void RegisterEntities(
        YetAnotherBusWrapperBuilder builder,
        IHealthChecksTestCase testCase,
        TestCaseScope scope
    )
    {
        testCase.ConfigureBus(builder);
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    scope.ConfigureNamespace(options);
                    testCase.ConfigureQueueNamespace(options);
                }
            );
        builder.AddNamespace(testCase.TopicNamespaceName)
            .Configure(
                options =>
                {
                    scope.ConfigureNamespace(options);
                    testCase.ConfigureTopicNamespace(options);
                }
            );
        builder.AddQueue<ReportGenerated>(
            testCase.QueueLogicalName,
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName(testCase.QueueLogicalName);
                        testCase.ConfigureQueue(options);
                    }
                );
                queue.AddConsumer<RecordingConsumer<ReportGenerated>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            testCase.TopicLogicalName,
            topic =>
            {
                topic.UseNamespace(testCase.TopicNamespaceName);
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName(testCase.TopicLogicalName);
                        testCase.ConfigureTopic(options);
                    }
                );
                topic.AddSubscription<BillingConsumer>(
                    testCase.BillingSubscriptionName,
                    subscription => subscription.Options.Configure(
                        options => ConfigureSubscription(testCase, testCase.BillingSubscriptionName, options)
                    )
                );
                topic.AddSubscription<ShippingConsumer>(
                    testCase.ShippingSubscriptionName,
                    subscription => subscription.Options.Configure(
                        options => ConfigureSubscription(testCase, testCase.ShippingSubscriptionName, options)
                    )
                );
            }
        );
    }

    private static void ConfigureSubscription(
        IHealthChecksTestCase testCase,
        string subscriptionName,
        SubscriptionOptions options
    )
    {
        options.SubscriptionName = subscriptionName;
        testCase.ConfigureSubscription(subscriptionName, options);
    }
}

internal record HealthChecksTestResult(
    int TestCaseId,
    HealthStatus? OverallStatus,
    List<HealthCheckEntryDto> Entries,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
