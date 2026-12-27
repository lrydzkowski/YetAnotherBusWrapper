using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicConsuming.Data.TestCases;

// Sends one order to a topic with pre-created billing and shipping subscriptions, each with its own consumer.
// Expect: the billing and shipping consumers each receive one copy with the same message id, and no messages remain in
// either subscription.
internal class T01SingleMessage : ITopicConsumingTestCase
{
    public int TestCaseId => 1;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public bool TopicExistsBeforeStart => true;

    public IReadOnlyList<string> ExistingSubscriptionNames => ["billing", "shipping"];

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 2, OrderStatus.New)];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
    }
}
