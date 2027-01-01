using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data.TestCases;

// Registers the default namespace, a queue with a consumer, and a topic with one subscription, then sends an order to
// each entity and runs the health checks.
// Expect: The callback of each options instance runs once during startup, and sending and the health checks don't run
// any callback again.
internal class T01OneRegistrationOfEachKind : IOptionsInstancesTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<string> SenderLogicalNames => ["orders", "order-events"];

    public OrderPlaced Message => new("order-001", 2, OrderStatus.New);

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, OptionsCallbackCounter counter)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    counter.Count("Namespace default");
                    scope.ConfigureNamespace(options);
                    options.CreateOnStartup = true;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        counter.Count("Queue orders");
                        options.QueueName = scope.GetQueueName("orders");
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(_ => counter.Count("Queue consumer orders"));
            }
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        counter.Count("Topic order-events");
                        options.TopicName = scope.GetTopicName("order-events");
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        _ => counter.Count("Subscription order-events/billing")
                    )
                );
            }
        );
    }
}
