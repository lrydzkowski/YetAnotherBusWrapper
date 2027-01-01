using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerProcessing.Data.TestCases;

// Sends one order to a topic whose subscription has a 5 second lock duration and whose consumer ignores its
// cancellation token and holds the message for 8 seconds with MaxAutoLockRenewalDuration set to zero.
// Expect: the lock expires, so the order is handled twice (delivery counts 1 and 2), each delivery logs a warning about
// the lost lock and a processor error with source Complete, and the message remains in the subscription.
internal class T07SubscriptionLockRenewalDisabled : IConsumerProcessingTestCase
{
    public int TestCaseId => 7;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => "billing";

    public bool EntityExistsBeforeStart => true;

    public TimeSpan? LockDuration => TimeSpan.FromSeconds(5);

    public int? MaxConcurrentCalls => null;

    public TimeSpan? MaxAutoLockRenewalDuration => TimeSpan.Zero;

    public HoldPlan HoldPlan => HoldPlan.For(TimeSpan.FromSeconds(8)) with { ObservesCancellation = false };

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New)];

    public int DeliveriesToWaitFor => 2;
}
