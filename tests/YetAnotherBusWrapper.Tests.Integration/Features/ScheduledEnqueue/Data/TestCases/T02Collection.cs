using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ScheduledEnqueue.Data.TestCases;

// Sends a collection of three orders to a queue in one call with a scheduled enqueue time 5 seconds in the future.
// Expect: one batch of 3 messages is logged, all three messages are peeked as Scheduled for the requested time, nothing
// is delivered before that time, and each order is then delivered once.
internal class T02Collection : IScheduledEnqueueTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public TimeSpan ScheduleDelay => TimeSpan.FromSeconds(5);

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 1, OrderStatus.New),
        new("order-002", 2, OrderStatus.Paid),
        new("order-003", 3, OrderStatus.New)
    ];
}
