using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicConsuming.Data.TestCases;

// Sends one order to a topic whose configureMessage action sets the message id from the sanitized order id and adds a
// status application property.
// Expect: both subscriptions deliver a copy with message id order003 and application property status Paid, and no
// messages remain.
internal class T03MessagePropertiesFromContent : ITopicConsumingTestCase
{
    public int TestCaseId => 3;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public bool TopicExistsBeforeStart => true;

    public IReadOnlyList<string> ExistingSubscriptionNames => ["billing", "shipping"];

    public IReadOnlyList<OrderPlaced> Messages => [new("Order-003", 4, OrderStatus.Paid)];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdSanitizer.Sanitize(message.OrderId);
        serviceBusMessage.ApplicationProperties["status"] = message.Status.ToString();
    }
}
