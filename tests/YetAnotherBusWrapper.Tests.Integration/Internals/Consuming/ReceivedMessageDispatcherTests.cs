using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Internals.Consuming;

public class ReceivedMessageDispatcherTests
{
    private const string QueueLogicalName = "orders";

    [Fact]
    public async Task DispatchAsync_ShouldPassMessagePropertiesToConsumer()
    {
        DateTimeOffset enqueuedTime = new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
        ServiceBusReceivedMessage message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            BinaryData.FromString("""{"orderId":"order-001","quantity":2,"status":"Paid"}"""),
            "message-001",
            sessionId: "session-001",
            correlationId: "correlation-001",
            properties: new Dictionary<string, object> { ["region"] = "eu" },
            deliveryCount: 4,
            enqueuedTime: enqueuedTime
        );

        RecordedDelivery<OrderPlaced> delivery = await DispatchAsync(message);

        Assert.Equal(new OrderPlaced("order-001", 2, OrderStatus.Paid), delivery.Message);
        MessageContext context = delivery.Context;
        Assert.Equal("message-001", context.MessageId);
        Assert.Equal("correlation-001", context.CorrelationId);
        Assert.Equal("session-001", context.SessionId);
        Assert.Equal(4, context.DeliveryCount);
        Assert.Equal(enqueuedTime, context.EnqueuedTime);
        KeyValuePair<string, object> property = Assert.Single(context.ApplicationProperties);
        Assert.Equal("region", property.Key);
        Assert.Equal("eu", property.Value);
    }

    [Fact]
    public async Task DispatchAsync_ShouldPassNullMessageIdToConsumer_WhenMessageHasNoId()
    {
        ServiceBusReceivedMessage message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            BinaryData.FromString("""{"orderId":"order-001","quantity":2,"status":"Paid"}"""),
            deliveryCount: 1
        );

        RecordedDelivery<OrderPlaced> delivery = await DispatchAsync(message);

        Assert.Equal(new OrderPlaced("order-001", 2, OrderStatus.Paid), delivery.Message);
        Assert.Null(delivery.Context.MessageId);
    }

    [Fact]
    public async Task DispatchAsync_ShouldLogStopAndLockLoss_WhenLockIsLostAfterStop()
    {
        using CancellationTokenSource stoppingSource = new();
        using CancellationTokenSource lockLostSource = new();

        List<string> levels = await DispatchCancelledAsync(
            stoppingSource,
            lockLostSource,
            stoppingSource,
            lockLostSource
        );

        Assert.Equal(["Warning", "Information"], levels);
    }

    [Fact]
    public async Task DispatchAsync_ShouldLogOnlyLockLoss_WhenStopFollowsLockLoss()
    {
        using CancellationTokenSource stoppingSource = new();
        using CancellationTokenSource lockLostSource = new();

        List<string> levels = await DispatchCancelledAsync(
            stoppingSource,
            lockLostSource,
            lockLostSource,
            stoppingSource
        );

        Assert.Equal(["Warning"], levels);
    }

    [Fact]
    public async Task DispatchAsync_ShouldLogSerializerExceptionOnce_WhenDeadLetteringFails()
    {
        LogCollector logs = new();
        using ILoggerFactory loggerFactory = LoggerFactory.Create(
            logging => logging.AddProvider(new LogCollectorProvider(logs))
        );
        await using ServiceProvider services = new ServiceCollection().BuildServiceProvider();
        ReceivedMessageDispatcher<OrderPlaced> dispatcher = new(
            typeof(FailingConsumer),
            QueueLogicalName,
            () => null,
            new JsonMessageSerializer(JsonMessageSerializer.CreateDefaultOptions()),
            loggerFactory.CreateLogger<ReceivedMessageDispatcher<OrderPlaced>>()
        );
        ServiceBusReceivedMessage message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            BinaryData.FromString("{"),
            "message-001",
            deliveryCount: 1
        );

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => dispatcher.DispatchAsync(
                services,
                new ReceivedMessage(message, RejectDeadLetteringAsync, CancellationToken.None),
                TestContext.Current.CancellationToken
            )
        );

        Assert.Equal(
            [
                $"Error: Failed to deserialize message 'message-001' from 'orders' as '{typeof(OrderPlaced).FullName}'",
                "Error: Failed to dead-letter message 'message-001' from 'orders' with reason 'DeserializationFailed'"
            ],
            logs.GetLogs().Select(log => $"{log.Level}: {log.Message}")
        );
    }

    private static async Task<List<string>> DispatchCancelledAsync(
        CancellationTokenSource stoppingSource,
        CancellationTokenSource lockLostSource,
        CancellationTokenSource firstCancelled,
        CancellationTokenSource secondCancelled
    )
    {
        ConsumerFailurePlan failurePlan = new(
            1,
            FailAsync: async (_, cancellationToken) =>
            {
                await firstCancelled.CancelAsync();
                await secondCancelled.CancelAsync();
                cancellationToken.ThrowIfCancellationRequested();
            }
        );
        LogCollector logs = new();
        using ILoggerFactory loggerFactory = LoggerFactory.Create(
            logging => logging.AddProvider(new LogCollectorProvider(logs))
        );
        await using ServiceProvider services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(new DeliveryRecorder<OrderPlaced>())
            .AddSingleton(failurePlan)
            .AddScoped<FailingConsumer>()
            .BuildServiceProvider();
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        ReceivedMessageDispatcher<OrderPlaced> dispatcher = new(
            typeof(FailingConsumer),
            QueueLogicalName,
            () => null,
            new JsonMessageSerializer(JsonMessageSerializer.CreateDefaultOptions()),
            loggerFactory.CreateLogger<ReceivedMessageDispatcher<OrderPlaced>>()
        );
        ServiceBusReceivedMessage message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            BinaryData.FromString("""{"orderId":"order-001","quantity":2,"status":"Paid"}"""),
            "message-001",
            deliveryCount: 1
        );

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => dispatcher.DispatchAsync(
                scope.ServiceProvider,
                new ReceivedMessage(message, RejectDeadLetteringAsync, lockLostSource.Token),
                stoppingSource.Token
            )
        );

        return logs.GetLogs().Select(log => log.Level).ToList();
    }

    private static async Task<RecordedDelivery<OrderPlaced>> DispatchAsync(ServiceBusReceivedMessage message)
    {
        DeliveryRecorder<OrderPlaced> recorder = new();
        await using ServiceProvider services = new ServiceCollection()
            .AddSingleton(recorder)
            .AddScoped<RecordingConsumer<OrderPlaced>>()
            .BuildServiceProvider();
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        ReceivedMessageDispatcher<OrderPlaced> dispatcher = new(
            typeof(RecordingConsumer<OrderPlaced>),
            QueueLogicalName,
            () => null,
            new JsonMessageSerializer(JsonMessageSerializer.CreateDefaultOptions()),
            NullLogger<ReceivedMessageDispatcher<OrderPlaced>>.Instance
        );

        await dispatcher.DispatchAsync(
            scope.ServiceProvider,
            new ReceivedMessage(message, RejectDeadLetteringAsync, CancellationToken.None),
            TestContext.Current.CancellationToken
        );

        return Assert.Single(recorder.GetDeliveries());
    }

    private static Task RejectDeadLetteringAsync(
        ServiceBusReceivedMessage message,
        string reason,
        string? description,
        CancellationToken cancellationToken
    )
    {
        throw new InvalidOperationException("The message must not be dead-lettered.");
    }
}
