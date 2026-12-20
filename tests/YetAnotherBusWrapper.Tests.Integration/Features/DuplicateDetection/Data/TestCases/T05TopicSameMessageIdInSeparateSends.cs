using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders with the same order ID in two separate SendAsync calls to a topic with a 1 minute duplicate
// detection window and one subscription.
// Expect: Both sends return Sent with message ID "order001", the topic requires duplicate detection, and only the first
// order reaches the subscription.
internal class T05TopicSameMessageIdInSeparateSends : IDuplicateDetectionTestCase
{
    public int TestCaseId => 5;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("order-001", 1, OrderStatus.New)],
        [new OrderPlaced("order-001", 2, OrderStatus.Paid)]
    ];

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;
}
