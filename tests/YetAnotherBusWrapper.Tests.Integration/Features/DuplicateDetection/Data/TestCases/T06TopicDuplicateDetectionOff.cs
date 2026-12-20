using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders with the same order ID in two separate SendAsync calls to a topic created with a zero duplicate
// detection window and one subscription.
// Expect: The topic is created without duplicate detection, both sends return Sent with message ID "order001", and both
// orders reach the subscription.
internal class T06TopicDuplicateDetectionOff : IDuplicateDetectionTestCase
{
    public int TestCaseId => 6;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.Zero;

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("order-001", 1, OrderStatus.New)],
        [new OrderPlaced("order-001", 2, OrderStatus.Paid)]
    ];

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;
}
