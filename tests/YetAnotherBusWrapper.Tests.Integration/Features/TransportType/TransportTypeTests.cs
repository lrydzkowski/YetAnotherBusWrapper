using System.Globalization;
using Azure.Messaging.ServiceBus;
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
using YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType;

[Collection(EmulatorTestCollection3.CollectionName)]
public class TransportTypeTests
{
    private const string Feature = "transport-type";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public TransportTypeTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task TransportType_ShouldConnectOverWebSockets(ITransportTypeTestCase testCase)
    {
        TransportTypeTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<TransportTypeTestResult> RunAsync(
        ITransportTypeTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        await using WebSocketRelay relay = new(scope.ConnectionString);
        await CreateEntityAsync(testCase, scope, cancellationToken);
        await SendExistingMessageAsync(testCase, scope, cancellationToken);
        DeliveryRecorder<OrderPlaced> recorder = new();

        SendOutcomeDto? send;
        SortedDictionary<string, HealthStatus> healthStatuses;
        using (IHost host = BuildHost(testCase, scope, relay, recorder))
        {
            await host.StartAsync(cancellationToken);
            send = await SendAsync(host, testCase.SentMessage, cancellationToken);
            await recorder.WaitForDeliveriesAsync(
                testCase.ExistingMessageBody is null ? 0 : 1,
                DeliveryTimeout,
                cancellationToken
            );
            healthStatuses = await GetHealthStatusesAsync(host, cancellationToken);
            await host.StopAsync(cancellationToken);
        }

        return new TransportTypeTestResult(
            testCase.TestCaseId,
            relay.HasAcceptedWebSocket,
            send,
            recorder.GetDeliveries().Select(delivery => delivery.Message).ToList(),
            await WaitForRemainingMessagesAsync(testCase, scope, cancellationToken),
            healthStatuses
        );
    }

    private static async Task CreateEntityAsync(
        ITransportTypeTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        if (testCase.EntityKind == ConsumerEntityKind.Queue)
        {
            await scope.CreateQueueAsync(testCase.LogicalName, cancellationToken);

            return;
        }

        string topicName = await scope.CreateTopicAsync(testCase.LogicalName, cancellationToken);
        await scope.Inspector.CreateSubscriptionAsync(topicName, testCase.SubscriptionName, cancellationToken);
    }

    private static async Task SendExistingMessageAsync(
        ITransportTypeTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        if (testCase.ExistingMessageBody is null)
        {
            return;
        }

        ServiceBusMessage message = new(testCase.ExistingMessageBody);
        if (testCase.EntityKind == ConsumerEntityKind.Queue)
        {
            await scope.Inspector.SendToQueueAsync(
                scope.GetQueueName(testCase.LogicalName),
                message,
                cancellationToken
            );

            return;
        }

        await scope.Inspector.SendToTopicAsync(scope.GetTopicName(testCase.LogicalName), message, cancellationToken);
    }

    private static IHost BuildHost(
        ITransportTypeTestCase testCase,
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
                services.AddHealthChecks().AddYetAnotherBusWrapper();
                services.AddYetAnotherBusWrapper(
                    builder => testCase.Configure(builder, scope, relay.ConnectionString)
                );
            }
        );
    }

    private static async Task<SendOutcomeDto?> SendAsync(
        IHost host,
        OrderPlaced? message,
        CancellationToken cancellationToken
    )
    {
        if (message is null)
        {
            return null;
        }

        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();

        return await SendOutcomeDto.CaptureAsync(() => sender.SendAsync(message, cancellationToken: cancellationToken));
    }

    private static async Task<SortedDictionary<string, HealthStatus>> GetHealthStatusesAsync(
        IHost host,
        CancellationToken cancellationToken
    )
    {
        HealthReport report = await host.Services.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(cancellationToken);

        return new SortedDictionary<string, HealthStatus>(
            report.Entries.ToDictionary(entry => entry.Key, entry => entry.Value.Status),
            StringComparer.Ordinal
        );
    }

    private static async Task<int> WaitForRemainingMessagesAsync(
        ITransportTypeTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        int expectedCount = testCase.SentMessage is null ? 0 : 1;
        using CancellationTokenSource timeoutSource = new(DeliveryTimeout);
        int count = await CountMessagesAsync(testCase, scope, cancellationToken);
        while (count < expectedCount && !timeoutSource.IsCancellationRequested)
        {
            await Task.Delay(PollInterval, cancellationToken);
            count = await CountMessagesAsync(testCase, scope, cancellationToken);
        }

        return count;
    }

    private static async Task<int> CountMessagesAsync(
        ITransportTypeTestCase testCase,
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<PeekedMessageDto> messages = testCase.EntityKind == ConsumerEntityKind.Queue
            ? await scope.Inspector.PeekQueueAsync(scope.GetQueueName(testCase.LogicalName), cancellationToken)
            : await scope.Inspector.PeekSubscriptionAsync(
                scope.GetTopicName(testCase.LogicalName),
                testCase.SubscriptionName,
                cancellationToken
            );

        return messages.Count;
    }
}

internal record TransportTypeTestResult(
    int TestCaseId,
    bool UsedWebSockets,
    SendOutcomeDto? Send,
    List<OrderPlaced> Deliveries,
    int RemainingMessageCount,
    SortedDictionary<string, HealthStatus> HealthStatuses
);
