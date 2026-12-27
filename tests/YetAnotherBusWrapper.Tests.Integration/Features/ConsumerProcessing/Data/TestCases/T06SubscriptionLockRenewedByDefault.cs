using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerProcessing.Data.TestCases;

// Sends one order to a topic whose subscription has a 5 second lock duration and whose consumer holds the message for 8
// seconds with default lock renewal.
// Expect: the order is handled once with delivery count 1, completion succeeds, the subscription is empty, and no
// processor errors are logged.
internal class T06SubscriptionLockRenewedByDefault : IConsumerProcessingTestCase
{
    public int TestCaseId => 6;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => "billing";

    public bool EntityExistsBeforeStart => true;

    public TimeSpan? LockDuration => TimeSpan.FromSeconds(5);

    public int? MaxConcurrentCalls => null;

    public TimeSpan? MaxAutoLockRenewalDuration => null;

    public HoldPlan HoldPlan => HoldPlan.For(TimeSpan.FromSeconds(8));

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New)];

    public int DeliveriesToWaitFor => 1;
}
