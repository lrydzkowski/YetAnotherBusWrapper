using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order with the message id set by MessageIdSanitizer from a correlation id that is null.
// Expect: the sanitizer falls back to a generated GUID message id, which SendAsync returns and the queued message
// carries.
internal class T09SanitizedMessageIdFromNull : ISendingTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.CorrelationId = null;
        serviceBusMessage.MessageId = MessageIdSanitizer.Sanitize(serviceBusMessage.CorrelationId);
    }
}
