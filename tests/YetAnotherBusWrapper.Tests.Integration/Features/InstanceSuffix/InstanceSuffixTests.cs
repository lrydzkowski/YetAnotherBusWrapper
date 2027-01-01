using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix;

[Collection(EmulatorTestCollection4.CollectionName)]
public class InstanceSuffixTests
{
    private const string ConsumerProcessorLogger = "ConsumerProcessor";
    private const string Feature = "instance-suffix";
    private const string WebsiteInstanceIdVariable = "WEBSITE_INSTANCE_ID";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public InstanceSuffixTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task InstanceSuffix_ShouldFollowInstanceNameProviderAcrossRestart(IInstanceSuffixTestCase testCase)
    {
        InstanceSuffixTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<InstanceSuffixTestResult> RunAsync(
        IInstanceSuffixTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        string? previousWebsiteInstanceId = Environment.GetEnvironmentVariable(WebsiteInstanceIdVariable);
        try
        {
            Environment.SetEnvironmentVariable(WebsiteInstanceIdVariable, testCase.WebsiteInstanceId);

            return await RunScenarioAsync(testCase, cancellationToken);
        }
        finally
        {
            Environment.SetEnvironmentVariable(WebsiteInstanceIdVariable, previousWebsiteInstanceId);
        }
    }

    private async Task<InstanceSuffixTestResult> RunScenarioAsync(
        IInstanceSuffixTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        List<string> entitiesAfterFirstRun = await RunHostAsync(testCase, scope, cancellationToken);
        List<string> entitiesAfterSecondRun = await RunHostAsync(testCase, scope, cancellationToken);
        InstanceSuffixReplacer suffixReplacer = new(
            scope.Logs.GetLogs().Where(log => log.Logger != ConsumerProcessorLogger).ToList()
        );

        return new InstanceSuffixTestResult(
            testCase.TestCaseId,
            suffixReplacer.ReplaceInEntityNames(entitiesAfterFirstRun),
            suffixReplacer.ReplaceInEntityNames(entitiesAfterSecondRun),
            suffixReplacer.GetLogs()
        );
    }

    private static async Task<List<string>> RunHostAsync(
        IInstanceSuffixTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        using IHost host = BuildHost(testCase, scope);
        await host.StartAsync(cancellationToken);
        await host.StopAsync(cancellationToken);

        return
        [
            .. await scope.GetQueueNamesAsync(cancellationToken),
            .. await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken)
        ];
    }

    private static IHost BuildHost(IInstanceSuffixTestCase testCase, TestCaseScope scope)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(new DeliveryRecorder<OrderPlaced>());
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace().Configure(scope.ConfigureNamespace);
                        testCase.Register(builder, scope);
                    }
                );
            }
        );
    }
}

internal record InstanceSuffixTestResult(
    int TestCaseId,
    List<string> EntitiesAfterFirstRun,
    List<string> EntitiesAfterSecondRun,
    List<CapturedLogDto> Logs
);
