using System.Globalization;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts;

public class AdministrationTimeoutsTests
{
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task AdministrationTimeouts_ShouldFollowFailureSettings(IAdministrationTimeoutsTestCase testCase)
    {
        AdministrationTimeoutsTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private static async Task<AdministrationTimeoutsTestResult> RunAsync(
        IAdministrationTimeoutsTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using AdministrationEndpointStub endpoint = new();
        LogCollector logs = new();

        bool started = false;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, endpoint, logs);
            await StartAsync(host, testCase, endpoint, cancellationToken);
            started = true;
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new AdministrationTimeoutsTestResult(
            testCase.TestCaseId,
            started,
            endpoint.GetRequests(),
            logs.GetLogs(),
            thrownException
        );
    }

    private static async Task StartAsync(
        IHost host,
        IAdministrationTimeoutsTestCase testCase,
        AdministrationEndpointStub endpoint,
        CancellationToken cancellationToken
    )
    {
        using CancellationTokenSource startup = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        Task startTask = host.StartAsync(startup.Token);
        if (testCase.CancelStartupAfterRequests is { } requestCount)
        {
            Task requestsTask = endpoint.WaitForRequestsAsync(requestCount, startup.Token);
            await Task.WhenAny(requestsTask, startTask);
            await startup.CancelAsync();
        }

        await startTask;
    }

    private static IHost BuildHost(
        IAdministrationTimeoutsTestCase testCase,
        AdministrationEndpointStub endpoint,
        LogCollector logs
    )
    {
        return TestHostBuilder.Build(
            logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace()
                        .Configure(
                            options =>
                            {
                                options.ConnectionString = endpoint.ConnectionString;
                                options.AdministrationConnectionString = endpoint.ConnectionString;
                                testCase.ConfigureNamespace(options);
                            }
                        );
                    testCase.RegisterEntities(builder);
                }
            )
        );
    }
}

internal record AdministrationTimeoutsTestResult(
    int TestCaseId,
    bool Started,
    List<string> Requests,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
