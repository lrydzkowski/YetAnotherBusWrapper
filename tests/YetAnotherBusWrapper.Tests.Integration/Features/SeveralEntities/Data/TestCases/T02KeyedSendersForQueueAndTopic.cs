using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one message type for queue 'orders' and topic 'order-events' and sends one order through the keyed sender
// of each.
// Expect: the queue holds only the first order, and the subscription of the topic holds only the second one.
internal class T02KeyedSendersForQueueAndTopic : ISeveralEntitiesTestCase
{
    public int TestCaseId => 2;

    public IReadOnlyList<string> QueueLogicalNames => ["orders"];

    public IReadOnlyList<string> TopicLogicalNames => ["order-events"];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("order-events", new OrderPlaced("order-002", 2, OrderStatus.Paid))
    ];

    public bool MessagesAreConsumed => false;

    public bool DisposeAsynchronously => false;

    public void RegisterQueueConsumer(QueueBuilder<OrderPlaced> queue)
    {
    }

    public void RegisterTopicConsumer(TopicBuilder<OrderPlaced> topic)
    {
    }
}
