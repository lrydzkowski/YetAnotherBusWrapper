using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data.TestCases;

// Registers queue 'orders' in one callback with its options, two ConfigureMessage calls, two ConfigureCreateOptions
// calls, and a consumer, then sends one order through the unkeyed sender and one through the keyed sender.
// Expect: the queue is created with a 45 second lock duration and a max delivery count of 7, and the consumer receives
// both orders with the 'order-id' and 'quantity' application properties.
internal class T01QueueWithConsumer : IEntityBuildersTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<SentOrder> Orders =>
    [
        new(null, new OrderPlaced("order-001", 1, OrderStatus.New), 1),
        new("orders", new OrderPlaced("order-002", 2, OrderStatus.Paid), 1)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.CreateOnStartup = true;
                    }
                );
                queue.ConfigureMessage(
                    (message, order) => message.ApplicationProperties["order-id"] = order.OrderId
                );
                queue.ConfigureMessage(
                    (message, order) => message.ApplicationProperties["quantity"] = order.Quantity
                );
                queue.ConfigureCreateOptions(options => options.LockDuration = TimeSpan.FromSeconds(45));
                queue.ConfigureCreateOptions(options => options.MaxDeliveryCount = 7);
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(options => options.MaxConcurrentCalls = 1);
            }
        );
    }
}
