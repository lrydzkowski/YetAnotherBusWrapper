using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Consuming.Data.TestCases;

// Sends one order to a queue with a registered queue consumer.
// Expect: the consumer receives the order once with delivery count 1 and a generated correlation ID, and the queue is
// empty afterwards.
internal class T01SingleMessage : IConsumingTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<OrderPlaced> MessagesSentAfterStop => [];
}
