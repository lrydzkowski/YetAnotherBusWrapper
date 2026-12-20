using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders with the same order ID in two separate SendAsync calls to a queue created with a zero duplicate
// detection window.
// Expect: The queue is created without duplicate detection, both sends return Sent with message ID "order001", and both
// orders stay in the queue.
internal class T04DuplicateDetectionOff : IDuplicateDetectionTestCase
{
    public int TestCaseId => 4;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.Zero;

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("order-001", 1, OrderStatus.New)],
        [new OrderPlaced("order-001", 2, OrderStatus.Paid)]
    ];
}
