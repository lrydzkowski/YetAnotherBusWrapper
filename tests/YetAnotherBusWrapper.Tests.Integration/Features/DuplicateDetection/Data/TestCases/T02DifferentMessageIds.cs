using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders with different order IDs in two separate SendAsync calls to a queue with a 1 minute duplicate
// detection window.
// Expect: Both sends return Sent with message IDs "order001" and "order002", and both orders stay in the queue.
internal class T02DifferentMessageIds : IDuplicateDetectionTestCase
{
    public int TestCaseId => 2;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("order-001", 1, OrderStatus.New)],
        [new OrderPlaced("order-002", 2, OrderStatus.Paid)]
    ];
}
