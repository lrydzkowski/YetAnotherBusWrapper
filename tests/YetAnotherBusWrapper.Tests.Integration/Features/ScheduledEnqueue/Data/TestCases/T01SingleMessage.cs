using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ScheduledEnqueue.Data.TestCases;

// Sends one order to a queue with a scheduled enqueue time 5 seconds in the future.
// Expect: SendAsync returns Sent, the message is peeked as Scheduled for the requested time, nothing is delivered
// before that time, and the consumer then receives the order once.
internal class T01SingleMessage : IScheduledEnqueueTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public TimeSpan ScheduleDelay => TimeSpan.FromSeconds(5);

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New)];
}
