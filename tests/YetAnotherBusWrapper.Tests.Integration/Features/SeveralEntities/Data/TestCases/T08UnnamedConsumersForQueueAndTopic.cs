using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one message type for a queue and a topic, and one consumer class for both without naming the entities.
// Expect: each registration finds the only entity of its kind, the consumer receives both orders, and no messages
// remain.
internal class T08UnnamedConsumersForQueueAndTopic : ISeveralEntitiesTestCase
{
    public int TestCaseId => 8;

    public IReadOnlyList<string> QueueLogicalNames => ["orders"];

    public IReadOnlyList<string> TopicLogicalNames => ["order-events"];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("order-events", new OrderPlaced("order-002", 2, OrderStatus.Paid))
    ];

    public bool MessagesAreConsumed => true;

    public bool DisposeAsynchronously => true;

    public void RegisterConsumers(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>();
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(SubscriptionName)
            .Configure(options => options.SubscriptionName = SubscriptionName);
    }
}
