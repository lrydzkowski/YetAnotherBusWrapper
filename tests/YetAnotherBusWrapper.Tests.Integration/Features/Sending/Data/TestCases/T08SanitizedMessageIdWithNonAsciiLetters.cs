using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order whose order id contains Polish letters, with the message id set by MessageIdSanitizer.
// Expect: the message id keeps the non-ASCII letters in lowercase and drops the hyphen and slash, and SendAsync returns
// the same id that the queued message carries.
internal class T08SanitizedMessageIdWithNonAsciiLetters : ISendingTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("Zamówienie-ŁÓDŹ/008", 1, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdSanitizer.Sanitize(message.OrderId);
    }
}
