using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order whose order id has more than 128 letters and digits, with the message id set by MessageIdSanitizer.
// Expect: the message id is cut to the first 128 lowercase letters and digits, and SendAsync returns the same id that
// the queued message carries.
internal class T06SanitizedMessageIdLongerThanLimit : ISendingTestCase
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
        serviceBusMessage.MessageId = MessageIdSanitizer.Sanitize(message.OrderId);
    }
}
