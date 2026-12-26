using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order with the SendAsync extension method that takes a message and a cancellation token, and passes an
// already-cancelled token.
// Expect: SendAsync throws a TaskCanceledException, the queue stays empty, and nothing is logged.
internal class T11CancelledSendWithTokenOnly : ISendingTestCase
{
    public int TestCaseId => 11;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => true;

    public bool CancelSend => true;

    public OrderPlaced Message => new("order-001", 3, OrderStatus.Paid);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
    }
}
