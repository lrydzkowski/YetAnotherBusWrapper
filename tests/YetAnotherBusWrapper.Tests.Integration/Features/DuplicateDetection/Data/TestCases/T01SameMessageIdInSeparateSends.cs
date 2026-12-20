using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders with the same order ID in two separate SendAsync calls to a queue with a 1 minute duplicate
// detection window.
// Expect: Both sends return Sent with message ID "order001", the queue requires duplicate detection, and only the first
// order stays in the queue.
internal class T01SameMessageIdInSeparateSends : IDuplicateDetectionTestCase
{
    public int TestCaseId => 1;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("order-001", 1, OrderStatus.New)],
        [new OrderPlaced("order-001", 2, OrderStatus.Paid)]
    ];
}
