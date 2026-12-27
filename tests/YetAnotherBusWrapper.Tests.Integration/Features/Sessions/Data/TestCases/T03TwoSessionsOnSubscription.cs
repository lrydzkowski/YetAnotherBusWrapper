using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sessions.Data.TestCases;

// Sends three orders each for sessions customer-a and customer-b, interleaved, to a topic with a pre-created session
// subscription consumed with MaxConcurrentSessions 2.
// Expect: each session receives its orders in send order (001, 002, 003) from the billing subscription, and two
// deliveries run concurrently.
internal class T03TwoSessionsOnSubscription : ISessionsTestCase
{
    public int TestCaseId => 3;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => "billing";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public bool TopicExistsBeforeStart => true;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [new("billing", true)];

    public bool CreateOnStartup => false;

    public bool FailStartupOnProvisioningError => true;

    public bool SessionsEnabled => true;

    public int MaxConcurrentSessions => 2;

    public TimeSpan? SessionIdleTimeout => TimeSpan.FromSeconds(2);

    public HoldPlan HoldPlan => new(2, TimeSpan.FromSeconds(1));

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("customer-a-001", 1, OrderStatus.New),
        new("customer-b-001", 1, OrderStatus.New),
        new("customer-a-002", 2, OrderStatus.Paid),
        new("customer-b-002", 2, OrderStatus.Paid),
        new("customer-a-003", 3, OrderStatus.New),
        new("customer-b-003", 3, OrderStatus.New)
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.SessionId = message.OrderId[..message.OrderId.LastIndexOf('-')];
    }
}
