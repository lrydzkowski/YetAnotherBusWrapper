using System.Globalization;
using Azure.Messaging.ServiceBus;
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
using YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.SlowConnectionTestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle;

[Collection(EmulatorTestCollection6.CollectionName)]
public class SlowConnectionTests
{
    private const string Feature = "slow-connection";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public SlowConnectionTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task SlowConnection_ShouldNotFailShutdown(ISlowConnectionTestCase testCase)
    {
        SlowConnectionTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<SlowConnectionTestResult> RunAsync(
        ISlowConnectionTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await using WebSocketRelay relay = new(scope.ConnectionString);
        DeliveryRecorder<OrderPlaced> recorder = new();

        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, relay, recorder);
            await host.StartAsync(cancellationToken);
            await host.Services.GetRequiredService<IMessageSender<OrderPlaced>>()
                .SendAsync(testCase.Order, cancellationToken);
            await recorder.WaitForDeliveriesAsync(1, DeliveryTimeout, cancellationToken);
            relay.DelayResponses(testCase.ResponseDelayDuringShutdown);
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new SlowConnectionTestResult(
            testCase.TestCaseId,
            recorder.GetDeliveries(),
            await scope.GetQueueNamesAsync(cancellationToken),
            await scope.GetTopicAndSubscriptionNamesAsync(cancellationToken),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(
        ISlowConnectionTestCase testCase,
        TestCaseScope scope,
        WebSocketRelay relay,
        DeliveryRecorder<OrderPlaced> recorder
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
                        builder.AddNamespace()
                            .Configure(
                                options =>
                                {
                                    options.ConnectionString = relay.ConnectionString;
                                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                                }
                            );
                        testCase.RegisterEntity(builder, scope);
                    }
                );
            }
        );
    }
}

internal record SlowConnectionTestResult(
    int TestCaseId,
    List<RecordedDelivery<OrderPlaced>> Deliveries,
    List<string> QueuesAfterStop,
    List<string> TopicsAfterStop,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
