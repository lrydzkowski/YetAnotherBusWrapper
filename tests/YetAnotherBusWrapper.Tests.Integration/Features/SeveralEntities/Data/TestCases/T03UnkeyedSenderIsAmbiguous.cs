using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one message type for a queue and two topics, then sends through the unkeyed sender and a keyed one.
// Expect: resolving the unkeyed sender throws InvalidOperationException that names OrderPlaced and the three keys. The
// keyed sender still works, so only its topic holds an order.
internal class T03UnkeyedSenderIsAmbiguous : ISeveralEntitiesTestCase
{
    public int TestCaseId => 3;

    public IReadOnlyList<string> QueueLogicalNames => ["orders"];

    public IReadOnlyList<string> TopicLogicalNames => ["order-events", "order-events-copy"];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new(null, new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("order-events-copy", new OrderPlaced("order-002", 2, OrderStatus.Paid))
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
