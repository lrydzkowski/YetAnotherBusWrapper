using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sessions.Data.TestCases;

// Lets the wrapper create the billing session subscription on startup, then sends two orders each for sessions
// customer-a and customer-b to the topic, interleaved.
// Expect: creation of subscription 'orders/billing' is logged, each session receives its orders in send order, and two
// deliveries run concurrently.
internal class T05SubscriptionCreatedOnStartup : ISessionsTestCase
{
    public int TestCaseId => 5;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => "billing";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public bool TopicExistsBeforeStart => true;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public bool CreateOnStartup => true;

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
        new("customer-b-002", 2, OrderStatus.Paid)
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.SessionId = message.OrderId[..message.OrderId.LastIndexOf('-')];
    }
}
