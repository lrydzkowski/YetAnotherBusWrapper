using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends "order-001", "order-002" and "ORDER-001" in one SendAsync call to a queue with a 1 minute duplicate detection
// window.
// Expect: One batch of 3 messages is sent with message IDs "order001", "order002", "order001", and the queue keeps only
// the first two orders because the sanitized ID of "ORDER-001" repeats "order001".
internal class T03SameMessageIdInOneCollection : IDuplicateDetectionTestCase
{
    public int TestCaseId => 3;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [
            new OrderPlaced("order-001", 1, OrderStatus.New),
            new OrderPlaced("order-002", 2, OrderStatus.New),
            new OrderPlaced("ORDER-001", 3, OrderStatus.Paid)
        ]
    ];
}
