using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one message type for queues 'orders' and 'orders-copy' and sends one order through the keyed sender of
// each.
// Expect: the two keys resolve different senders, and each queue holds only the order sent with its key.
internal class T01KeyedSendersForTwoQueues : ISeveralEntitiesTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<string> QueueLogicalNames => ["orders", "orders-copy"];

    public IReadOnlyList<string> TopicLogicalNames => [];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("orders-copy", new OrderPlaced("order-002", 2, OrderStatus.Paid))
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
