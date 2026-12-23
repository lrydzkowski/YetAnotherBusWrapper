using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data.TestCases;

// Registers one message type for two queues and one consumer class for both, then sends one order to each queue.
// Expect: the consumer receives both orders, and no messages remain in either queue.
internal class T07OneConsumerForTwoQueues : ISeveralEntitiesTestCase
{
    public int TestCaseId => 7;

    public IReadOnlyList<string> QueueLogicalNames => ["orders", "orders-copy"];

    public IReadOnlyList<string> TopicLogicalNames => [];

    public string SubscriptionName => "billing";

    public IReadOnlyList<SenderMessage> Messages =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New)),
        new("orders-copy", new OrderPlaced("order-002", 2, OrderStatus.Paid))
    ];

    public bool MessagesAreConsumed => true;

    public bool DisposeAsynchronously => true;

    public void RegisterConsumers(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("orders");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("orders-copy");
    }
}
