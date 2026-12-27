using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one topic, sends through the keyed and the unkeyed sender, and disposes the service provider
// asynchronously.
// Expect: both senders are the same instance, the subscription holds both orders, and disposal throws nothing.
internal class T05OneEntityDisposedAsynchronously : ISeveralEntitiesTestCase
{
    public int TestCaseId => 5;

    public IReadOnlyList<string> QueueLogicalNames => [];

    public IReadOnlyList<string> TopicLogicalNames => ["order-events"];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new("order-events", new OrderPlaced("order-001", 1, OrderStatus.New)),
        new(null, new OrderPlaced("order-002", 2, OrderStatus.Paid))
    ];

    public bool MessagesAreConsumed => false;

    public bool DisposeAsynchronously => true;

    public void RegisterQueueConsumer(QueueBuilder<OrderPlaced> queue)
    {
    }

    public void RegisterTopicConsumer(TopicBuilder<OrderPlaced> topic)
    {
    }
}
