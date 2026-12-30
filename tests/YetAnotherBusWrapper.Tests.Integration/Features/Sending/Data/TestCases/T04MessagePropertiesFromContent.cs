using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order whose configureMessage action sets the message id from the order id with MessageIdBuilder, the
// session id from the raw order id, and status and quantity application properties.
// Expect: SendAsync returns message id order_abc-004/eu, and the queued message has that id, session id
// Order_ABC-004/eu, and application properties status Paid and quantity 2.
internal class T04MessagePropertiesFromContent : ISendingTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("Order_ABC-004/eu", 2, OrderStatus.Paid);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
        serviceBusMessage.SessionId = message.OrderId;
        serviceBusMessage.ApplicationProperties["status"] = message.Status.ToString();
        serviceBusMessage.ApplicationProperties["quantity"] = message.Quantity;
    }
}
