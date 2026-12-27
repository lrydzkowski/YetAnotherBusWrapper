using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Consuming.Data.TestCases;

// Sends three orders to a queue one by one with a registered queue consumer.
// Expect: each order is delivered once to a separate consumer instance with delivery count 1, and the queue is empty
// afterwards.
internal class T02SeveralMessagesSentOneByOne : IConsumingTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 1, OrderStatus.New),
        new("order-002", 2, OrderStatus.Paid),
        new("order-003", 3, OrderStatus.New)
    ];

    public IReadOnlyList<OrderPlaced> MessagesSentAfterStop => [];
}
