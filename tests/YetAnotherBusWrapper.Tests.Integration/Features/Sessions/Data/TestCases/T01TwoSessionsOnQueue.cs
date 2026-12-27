using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sessions.Data.TestCases;

// Sends three orders each for sessions customer-a and customer-b, interleaved, to a pre-created session queue consumed
// with MaxConcurrentSessions 2.
// Expect: each session receives its orders in send order (001, 002, 003), two deliveries run concurrently, and no
// exception is thrown.
internal class T01TwoSessionsOnQueue : ISessionsTestCase
{
    public int TestCaseId => 1;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public IReadOnlyList<ExistingQueue> ExistingQueues => [new("orders", true)];

    public bool TopicExistsBeforeStart => false;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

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
