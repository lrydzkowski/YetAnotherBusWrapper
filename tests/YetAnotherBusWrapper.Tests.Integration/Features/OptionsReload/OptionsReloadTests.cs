using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;
using YetAnotherBusWrapper.Tests.Integration.Common.Services;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;
using YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload;

[Collection(EmulatorTestCollection6.CollectionName)]
public class OptionsReloadTests
{
    private const string Feature = "options-reload";
    private const string NamespaceSectionName = "Namespace";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public OptionsReloadTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task OptionsReload_ShouldKeepOptionsReadAtStartup(IOptionsReloadTestCase testCase)
    {
        OptionsReloadTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<OptionsReloadTestResult> RunAsync(
        IOptionsReloadTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await CreateExistingQueuesAsync(testCase, scope, cancellationToken);
        DeliveryRecorder<ReportGenerated> recorder = new();
        IConfigurationRoot configuration = BuildConfiguration(testCase, scope);

        bool started = false;
        List<string>? queuesAfterStart = null;
        SendOutcomeDto? send = null;
        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, configuration, scope, recorder);
            await host.StartAsync(cancellationToken);
            started = true;
            queuesAfterStart = await scope.GetQueueNamesAsync(cancellationToken);
            ReloadConfiguration(testCase, configuration, testCase.GetChangedOptions(scope));
            send = await SendOutcomeDto.CaptureAsync(
                () => host.Services.GetRequiredService<IMessageSender<ReportGenerated>>()
                    .SendAsync(testCase.Message, cancellationToken: cancellationToken)
            );
            await recorder.WaitForDeliveriesAsync(testCase.ExpectedDeliveries, DeliveryTimeout, cancellationToken);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new OptionsReloadTestResult(
            testCase.TestCaseId,
            started,
            queuesAfterStart,
            send,
            recorder.GetDeliveries(),
            await scope.GetQueueNamesAsync(cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static async Task CreateExistingQueuesAsync(
        IOptionsReloadTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        foreach (string queueLogicalName in testCase.ExistingQueueLogicalNames)
        {
            await scope.CreateQueueAsync(queueLogicalName, cancellationToken);
        }
    }

    private static IConfigurationRoot BuildConfiguration(IOptionsReloadTestCase testCase, TestCaseScope scope)
    {
        Dictionary<string, string?> settings = new()
        {
            [$"{NamespaceSectionName}:ConnectionString"] = scope.ConnectionString,
            [$"{NamespaceSectionName}:AdministrationConnectionString"] = scope.AdministrationConnectionString,
            [GetKey(testCase, "QueueName")] = scope.GetQueueName(testCase.QueueLogicalName)
        };
        foreach ((string key, string? value) in testCase.GetInitialOptions(scope))
        {
            settings[GetKey(testCase, key)] = value;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }

    private static void ReloadConfiguration(
        IOptionsReloadTestCase testCase,
        IConfigurationRoot configuration,
        Dictionary<string, string?> options
    )
    {
        foreach ((string key, string? value) in options)
        {
            configuration[GetKey(testCase, key)] = value;
        }

        configuration.Reload();
    }

    private static string GetKey(IOptionsReloadTestCase testCase, string optionName)
    {
        return $"{testCase.QueueLogicalName}:{optionName}";
    }

    private static IHost BuildHost(
        IOptionsReloadTestCase testCase,
        IConfiguration configuration,
        TestCaseScope scope,
        DeliveryRecorder<ReportGenerated> recorder
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorder);
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace().Bind(configuration.GetSection(NamespaceSectionName));
                        builder.AddQueue<ReportGenerated>(
                            testCase.QueueLogicalName,
                            queue =>
                            {
                                queue.Options.Bind(configuration.GetSection(testCase.QueueLogicalName));
                                queue.AddConsumer<RecordingConsumer<ReportGenerated>>();
                            }
                        );
                    }
                );
            }
        );
    }
}

internal record OptionsReloadTestResult(
    int TestCaseId,
    bool Started,
    List<string>? QueuesAfterStart,
    SendOutcomeDto? Send,
    List<RecordedDelivery<ReportGenerated>> Deliveries,
    List<string> QueuesAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
