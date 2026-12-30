using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order whose order id has 129 characters and ends with a Polish letter, with the message id set by
// MessageIdBuilder.
// Expect: the message id is the lowercase hex SHA-256 hash of the UTF-8 bytes of the lowercase order id, and SendAsync
// returns the same id that the queued message carries.
internal class T13MessageIdFromContentOverLimit : ISendingTestCase
{
    public int TestCaseId => 13;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new(new string('A', 128) + "Ł", 1, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
    }
}
