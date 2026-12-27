using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order after UseMessageSerializer replaces the JSON serializer with PlainTextMessageSerializer.
// Expect: the queued message has content type text/plain and the record's ToString output as its body.
internal class T03ReplacedMessageSerializer : ISendingTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("order-003", 7, OrderStatus.Paid);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.UseMessageSerializer<PlainTextMessageSerializer>();
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
    }
}
