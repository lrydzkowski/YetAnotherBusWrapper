using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures;

[Collection(EmulatorTestCollection6.CollectionName)]
public class AdministrationClientFailuresTests
{
    private const string Feature = "admin-client-failures";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public AdministrationClientFailuresTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task AdministrationClientFailures_ShouldBeHandledAsProvisioningFailures(
        IAdministrationClientFailuresTestCase testCase
    )
    {
        AdministrationClientFailuresTestResult result = await RunAsync(
            testCase,
            TestContext.Current.CancellationToken
        );

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<AdministrationClientFailuresTestResult> RunAsync(
        IAdministrationClientFailuresTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await PrepareEntitiesAsync(testCase, scope, cancellationToken);

        bool started = false;
        bool stopped = false;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope);
            await host.StartAsync(cancellationToken);
            started = true;
            await host.StopAsync(cancellationToken);
            stopped = true;
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new AdministrationClientFailuresTestResult(
            testCase.TestCaseId,
            started,
            stopped,
            await scope.GetQueueNamesAsync(cancellationToken),
            await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task PrepareEntitiesAsync(
        IAdministrationClientFailuresTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        foreach (string queueLogicalName in testCase.ExistingQueues)
        {
            await scope.CreateQueueAsync(queueLogicalName, cancellationToken);
        }

        foreach (string topicLogicalName in testCase.ExistingTopics)
        {
            await scope.CreateTopicAsync(topicLogicalName, cancellationToken);
        }

        foreach (ExistingSubscription subscription in testCase.ExistingSubscriptions)
        {
            await scope.Inspector.CreateSubscriptionAsync(
                scope.GetTopicName(subscription.TopicLogicalName),
                subscription.Name,
                cancellationToken
            );
        }
    }

    private static IHost BuildHost(IAdministrationClientFailuresTestCase testCase, TestCaseScope scope)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(new DeliveryRecorder<OrderPlaced>());
                services.AddYetAnotherBusWrapper(builder => testCase.Register(builder, scope));
            }
        );
    }
}

internal record AdministrationClientFailuresTestResult(
    int TestCaseId,
    bool Started,
    bool Stopped,
    List<string> QueuesAfterStop,
    List<string> TopicsAndSubscriptionsAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
