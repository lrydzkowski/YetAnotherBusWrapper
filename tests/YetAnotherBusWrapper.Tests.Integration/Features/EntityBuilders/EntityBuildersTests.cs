using System.Globalization;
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
using YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data;
using YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data.TestCases;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders;

[Collection(EmulatorTestCollection6.CollectionName)]
public class EntityBuildersTests
{
    private const string Feature = "entity-builders";

    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(100);

    private readonly ServiceBusEmulatorFixture _emulator;
    private readonly VerifySettings _verifySettings = VerifySettingsBuilder.Build();

    public EntityBuildersTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
        _verifySettings.ScrubMember<MessageContext>(context => context.EnqueuedTime);
    }

    public static IEnumerable<object[]> TestCases =>
        TestCasesGenerator.Generate().Select(testCase => (object[])[testCase]);

    [Theory]
    [MemberData(nameof(TestCases))]
    public async Task EntityBuilders_ShouldRegisterWholeEntityInCallback(IEntityBuildersTestCase testCase)
    {
        EntityBuildersTestResult result = await RunAsync(testCase, TestContext.Current.CancellationToken);

        await Verify(result, _verifySettings)
            .UseParameters(testCase.TestCaseId.ToString("D3", CultureInfo.InvariantCulture));
    }

    private async Task<EntityBuildersTestResult> RunAsync(
        IEntityBuildersTestCase testCase,
        CancellationToken cancellationToken
    )
    {
        await using TestCaseScope scope = new(_emulator, Feature, testCase.TestCaseId);
        ConsumerRecorders recorders = new();
        List<OrderOutcomeDto> sendOutcomes = [];

        ThrownException? thrownException = null;
        try
        {
            using IHost host = BuildHost(testCase, scope, recorders);
            await host.StartAsync(cancellationToken);
            sendOutcomes.AddRange(await SendAsync(host.Services, testCase.Orders, recorders, cancellationToken));
            await host.StopAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            thrownException = ThrownException.From(exception);
        }

        return new EntityBuildersTestResult(
            testCase.TestCaseId,
            await GetQueuesAsync(scope, cancellationToken),
            await GetTopicsAsync(scope, cancellationToken),
            sendOutcomes,
            recorders.GetDeliveries(),
            scope.Logs.GetLogs(),
            thrownException
        );
    }

    private static IHost BuildHost(
        IEntityBuildersTestCase testCase,
        TestCaseScope scope,
        ConsumerRecorders recorders
    )
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services =>
            {
                services.AddSingleton(recorders.Recording);
                services.AddKeyedSingleton(BillingConsumer.RecorderKey, recorders.Billing);
                services.AddKeyedSingleton(ShippingConsumer.RecorderKey, recorders.Shipping);
                services.AddYetAnotherBusWrapper(builder => testCase.Register(builder, scope));
            }
        );
    }

    private static async Task<List<OrderOutcomeDto>> SendAsync(
        IServiceProvider services,
        IReadOnlyList<SentOrder> orders,
        ConsumerRecorders recorders,
        CancellationToken cancellationToken
    )
    {
        List<OrderOutcomeDto> outcomes = [];
        int expectedDeliveryCount = 0;
        foreach (SentOrder order in orders)
        {
            SendOutcomeDto outcome = await SendOutcomeDto.CaptureAsync(
                () => ResolveSender(services, order.SenderKey).SendAsync(order.Order, cancellationToken)
            );
            outcomes.Add(new OrderOutcomeDto(order.SenderKey, outcome));
            expectedDeliveryCount += order.ExpectedDeliveryCount;
            await recorders.WaitForDeliveriesAsync(expectedDeliveryCount, cancellationToken);
        }

        return outcomes;
    }

    private static IMessageSender<OrderPlaced> ResolveSender(IServiceProvider services, string? senderKey)
    {
        return senderKey is null
            ? services.GetRequiredService<IMessageSender<OrderPlaced>>()
            : services.GetRequiredKeyedService<IMessageSender<OrderPlaced>>(senderKey);
    }

    private static async Task<List<QueuePropertiesDto>> GetQueuesAsync(
        TestCaseScope scope,
        CancellationToken cancellationToken
    )
    {
        List<QueuePropertiesDto> queues = [];
        foreach (string queueName in await scope.GetQueueNamesAsync(cancellationToken))
        {
            if (await scope.Inspector.GetQueueAsync(queueName, cancellationToken) is { } queue)
            {
                queues.Add(queue);
            }
        }

        return queues;
    }

    private static async Task<List<TopicDto>> GetTopicsAsync(TestCaseScope scope, CancellationToken cancellationToken)
    {
        List<TopicDto> topics = [];
        foreach (string topicName in await scope.GetTopicNamesAsync(cancellationToken))
        {
            if (await scope.Inspector.GetTopicAsync(topicName, cancellationToken) is { } topic)
            {
                topics.Add(
                    new TopicDto(topic, await scope.Inspector.GetSubscriptionsAsync(topicName, cancellationToken))
                );
            }
        }

        return topics;
    }

    private sealed class ConsumerRecorders
    {
        public DeliveryRecorder<OrderPlaced> Recording { get; } = new();

        public DeliveryRecorder<OrderPlaced> Billing { get; } = new();

        public DeliveryRecorder<OrderPlaced> Shipping { get; } = new();

        public List<ConsumerDeliveriesDto> GetDeliveries()
        {
            return
            [
                new ConsumerDeliveriesDto("RecordingConsumer", Recording.GetDeliveries()),
                new ConsumerDeliveriesDto(nameof(BillingConsumer), Billing.GetDeliveries()),
                new ConsumerDeliveriesDto(nameof(ShippingConsumer), Shipping.GetDeliveries())
            ];
        }

        public async Task WaitForDeliveriesAsync(int expectedCount, CancellationToken cancellationToken)
        {
            using CancellationTokenSource timeoutSource = new(DeliveryTimeout);
            while (GetDeliveryCount() < expectedCount && !timeoutSource.IsCancellationRequested)
            {
                await Task.Delay(PollInterval, cancellationToken);
            }
        }

        private int GetDeliveryCount()
        {
            return GetDeliveries().Sum(consumer => consumer.Deliveries.Count);
        }
    }
}

internal record EntityBuildersTestResult(
    int TestCaseId,
    List<QueuePropertiesDto> Queues,
    List<TopicDto> Topics,
    List<OrderOutcomeDto> SendOutcomes,
    List<ConsumerDeliveriesDto> Deliveries,
    List<CapturedLogDto> Logs,
    ThrownException? ThrownException
);
