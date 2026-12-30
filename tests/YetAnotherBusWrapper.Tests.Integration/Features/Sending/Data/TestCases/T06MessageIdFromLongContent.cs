using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order whose order id has 206 characters, with the message id set by MessageIdBuilder.
// Expect: the message id is the lowercase hex SHA-256 hash of the lowercase order id, and SendAsync returns the same id
// that the queued message carries.
internal class T06MessageIdFromLongContent : ISendingTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("ORDER-" + string.Concat(Enumerable.Repeat("Ab1-", 50)), 1, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
    }
}
