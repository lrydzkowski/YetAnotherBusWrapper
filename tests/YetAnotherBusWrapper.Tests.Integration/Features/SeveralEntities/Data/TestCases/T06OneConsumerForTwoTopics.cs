using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one message type for two topics and one consumer class for a subscription of each, then sends one order to
// each topic.
// Expect: the consumer receives both orders, and no messages remain in either subscription.
internal class T06OneConsumerForTwoTopics : ISeveralEntitiesTestCase
{
    public int TestCaseId => 6;

    public IReadOnlyList<string> QueueLogicalNames => [];

    public IReadOnlyList<string> TopicLogicalNames => ["order-events", "order-events-copy"];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new("order-events", new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("order-events-copy", new OrderPlaced("order-002", 2, OrderStatus.Paid))
    ];

    public bool MessagesAreConsumed => true;

    public bool DisposeAsynchronously => true;

    public void RegisterConsumers(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(
                SubscriptionName,
                topicLogicalEntityName: "order-events"
            )
            .Configure(options => options.SubscriptionName = SubscriptionName);
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(
                SubscriptionName,
                topicLogicalEntityName: "order-events-copy"
            )
            .Configure(options => options.SubscriptionName = SubscriptionName);
    }
}
