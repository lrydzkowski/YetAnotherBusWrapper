using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Consuming.Data.TestCases;

// Sends one order while the host runs, stops the host, then sends a second order.
// Expect: only the first order is delivered to the consumer, and the second order stays in the queue.
internal class T03MessageSentAfterHostStops : IConsumingTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New)];

    public IReadOnlyList<OrderPlaced> MessagesSentAfterStop => [new("order-002", 2, OrderStatus.Paid)];
}
