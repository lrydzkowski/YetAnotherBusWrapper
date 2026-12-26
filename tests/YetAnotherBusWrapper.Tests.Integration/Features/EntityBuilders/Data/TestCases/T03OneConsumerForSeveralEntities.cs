using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data.TestCases;

// Registers one consumer class in the callbacks of queues 'orders' and 'orders-copy' and topic 'order-events', all for
// one message type, then sends one order without a key and one through the keyed sender of each entity.
// Expect: resolving the unkeyed sender fails and lists the three keys, and the consumer receives the order sent to each
// entity.
internal class T03OneConsumerForSeveralEntities : IEntityBuildersTestCase
{
    public int TestCaseId => 3;

    public IReadOnlyList<SentOrder> Orders =>
    [
        new(null, new OrderPlaced("order-001", 1, OrderStatus.New), 0),
        new("orders", new OrderPlaced("order-002", 2, OrderStatus.New), 1),
        new("orders-copy", new OrderPlaced("order-003", 3, OrderStatus.Paid), 1),
        new("order-events", new OrderPlaced("order-004", 4, OrderStatus.Paid), 1)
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
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddQueue<OrderPlaced>(
            "orders-copy",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders-copy");
                        options.CreateOnStartup = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("order-events");
                        options.CreateOnStartup = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "billing";
                            options.CreateOnStartup = true;
                        }
                    )
                );
            }
        );
    }
}
