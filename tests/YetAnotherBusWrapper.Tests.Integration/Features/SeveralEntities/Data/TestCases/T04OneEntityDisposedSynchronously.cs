using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one queue, sends through the unkeyed and the keyed sender, and disposes the service provider synchronously.
// Expect: both senders are the same instance, the queue holds both orders, and disposal throws nothing.
internal class T04OneEntityDisposedSynchronously : ISeveralEntitiesTestCase
{
    public int TestCaseId => 4;

    public IReadOnlyList<string> QueueLogicalNames => ["orders"];

    public IReadOnlyList<string> TopicLogicalNames => [];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new(null, new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("orders", new OrderPlaced("order-002", 2, OrderStatus.Paid))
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
