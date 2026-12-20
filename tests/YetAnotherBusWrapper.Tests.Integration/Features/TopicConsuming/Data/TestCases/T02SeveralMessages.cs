using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicConsuming.Data.TestCases;

// Sends three orders one at a time to a topic with billing and shipping subscriptions.
// Expect: each consumer receives all three orders in send order with matching message ids, and no messages remain in
// either subscription.
internal class T02SeveralMessages : ITopicConsumingTestCase
{
    public int TestCaseId => 2;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public bool TopicExistsBeforeStart => true;

    public IReadOnlyList<string> ExistingSubscriptionNames => ["billing", "shipping"];

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 1, OrderStatus.New),
        new("order-002", 2, OrderStatus.Paid),
        new("order-003", 3, OrderStatus.New)
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
    }
}
