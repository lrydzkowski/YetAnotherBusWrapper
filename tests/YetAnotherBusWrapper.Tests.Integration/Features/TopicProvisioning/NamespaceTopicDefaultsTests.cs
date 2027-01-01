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
using YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning;

[Collection(EmulatorTestCollection3.CollectionName)]
public class NamespaceTopicDefaultsTests
{
    private const string Feature = "ns-topic-defaults";
    private const string ConsumerProcessorLogger = "ConsumerProcessor";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public NamespaceTopicDefaultsTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task NamespaceTopicDefaults_ShouldApplyToTopicsAndSubscriptions(
        INamespaceTopicDefaultsTestCase testCase
    )
    {
        NamespaceTopicDefaultsTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<NamespaceTopicDefaultsTestResult> RunAsync(
        INamespaceTopicDefaultsTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        foreach (string topicName in testCase.ExistingTopics)
        {
            await scope.CreateTopicAsync(topicName, cancellationToken);
        }

        bool started = false;
        List<string> entitiesAfterStart = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope);
            await host.StartAsync(cancellationToken);
            started = true;
            entitiesAfterStart = await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new NamespaceTopicDefaultsTestResult(
            testCase.TestCaseId,
            started,
            entitiesAfterStart,
            await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken),
            scope.Logs.GetLogs().Where(log => log.Logger != ConsumerProcessorLogger).ToList(),
            thrownException
        );
    }

    private static IHost BuildHost(INamespaceTopicDefaultsTestCase testCase, TestCaseScope scope)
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

internal record NamespaceTopicDefaultsTestResult(
    int TestCaseId,
    bool Started,
    List<string> EntitiesAfterStart,
    List<string> EntitiesAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
