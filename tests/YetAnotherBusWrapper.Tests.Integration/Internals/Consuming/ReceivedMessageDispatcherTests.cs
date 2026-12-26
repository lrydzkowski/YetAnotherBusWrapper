using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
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

    private static async Task<RecordedDelivery<OrderPlaced>> DispatchAsync(ServiceBusReceivedMessage message)
    {
        DeliveryRecorder<OrderPlaced> recorder = new();
        await using ServiceProvider services = new ServiceCollection()
            .AddSingleton(recorder)
            .AddScoped<RecordingConsumer<OrderPlaced>>()
            .BuildServiceProvider();
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        ReceivedMessageDispatcher<OrderPlaced> dispatcher = new(
            new ConsumerRegistration(typeof(OrderPlaced), typeof(RecordingConsumer<OrderPlaced>), QueueLogicalName),
            () => null,
            new JsonMessageSerializer(JsonMessageSerializer.CreateDefaultOptions()),
            NullLogger<ReceivedMessageDispatcher<OrderPlaced>>.Instance
        );

        await dispatcher.DispatchAsync(
            scope.ServiceProvider,
            new ReceivedMessage(message, RejectDeadLetteringAsync),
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
