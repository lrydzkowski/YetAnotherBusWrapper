using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances;

[Collection(EmulatorTestCollection2.CollectionName)]
public class OptionsCallbackRunsTests
{
    private const string Feature = "options-instances";

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public OptionsCallbackRunsTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task OptionsCallbacks_ShouldRunOnce(IOptionsInstancesTestCase testCase)
    {
        OptionsCallbackRunsTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<OptionsCallbackRunsTestResult> RunAsync(
        IOptionsInstancesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        OptionsCallbackCounter counter = new();

        List<OptionsCallbackRunsDto> runsAfterStart = [];
        List<SendStatus> sends = [];
        HealthStatus? healthStatus = null;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, counter);
            await host.StartAsync(cancellationToken);
            runsAfterStart = counter.GetRuns();
            sends = await SendAsync(host, testCase, cancellationToken);
            healthStatus = await CheckHealthAsync(host, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new OptionsCallbackRunsTestResult(
            testCase.TestCaseId,
            runsAfterStart,
            sends,
            healthStatus,
            counter.GetRuns(),
            thrownException
        );
    }

    private static async Task<List<SendStatus>> SendAsync(
        IHost host,
        IOptionsInstancesTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        List<SendStatus> statuses = [];
        foreach (string logicalName in testCase.SenderLogicalNames)
        {
            IMessageSender<OrderPlaced> sender =
                host.Services.GetRequiredKeyedService<IMessageSender<OrderPlaced>>(logicalName);
            SendResult result = await sender.SendAsync(testCase.Message, cancellationToken: cancellationToken);
            statuses.Add(result.Status);
        }

        return statuses;
    }

    private static async Task<HealthStatus> CheckHealthAsync(IHost host, CancellationToken cancellationToken)
    {
        HealthReport report = await host.Services.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(cancellationToken);

        return report.Status;
    }

    private static IHost BuildHost(
        IOptionsInstancesTestCase testCase,
        TestCaseScope scope,
        OptionsCallbackCounter counter
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(new DeliveryRecorder<OrderPlaced>());
                services.AddHealthChecks().AddYetAnotherBusWrapper();
                services.AddYetAnotherBusWrapper(builder => testCase.Configure(builder, scope, counter));
            }
        );
    }
}

internal record OptionsCallbackRunsTestResult(
    int TestCaseId,
    List<OptionsCallbackRunsDto> RunsAfterStart,
    List<SendStatus> Sends,
    HealthStatus? HealthStatus,
    List<OptionsCallbackRunsDto> RunsAfterStop,
    ThrownException? ThrownException
);
