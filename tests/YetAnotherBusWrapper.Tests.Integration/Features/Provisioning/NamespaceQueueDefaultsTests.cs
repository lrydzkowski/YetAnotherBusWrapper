using System.Globalization;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning;

[Collection(EmulatorTestCollection3.CollectionName)]
public class NamespaceQueueDefaultsTests
{
    private const string Feature = "ns-queue-defaults";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public NamespaceQueueDefaultsTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task NamespaceQueueDefaults_ShouldApplyToQueues(INamespaceQueueDefaultsTestCase testCase)
    {
        NamespaceQueueDefaultsTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<NamespaceQueueDefaultsTestResult> RunAsync(
        INamespaceQueueDefaultsTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        bool started = false;
        List<string> queuesAfterStart = [];
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope);
            await host.StartAsync(cancellationToken);
            started = true;
            queuesAfterStart = await scope.GetQueueNamesAsync(cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new NamespaceQueueDefaultsTestResult(
            testCase.TestCaseId,
            started,
            queuesAfterStart,
            await scope.GetQueueNamesAsync(cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(INamespaceQueueDefaultsTestCase testCase, TestCaseScope scope)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(builder => testCase.Register(builder, scope))
        );
    }
}

internal record NamespaceQueueDefaultsTestResult(
    int TestCaseId,
    bool Started,
    List<string> QueuesAfterStart,
    List<string> QueuesAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
