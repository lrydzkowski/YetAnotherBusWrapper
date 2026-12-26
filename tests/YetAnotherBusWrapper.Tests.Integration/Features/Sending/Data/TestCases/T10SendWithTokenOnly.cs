using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order to a queue with the SendAsync extension method that takes a message and a cancellation token.
// Expect: SendAsync returns Sent with a generated message id, and the queue holds one application/json message with a
// camelCase JSON body.
internal class T10SendWithTokenOnly : ISendingTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => true;

    public bool CancelSend => false;

    public OrderPlaced Message => new("order-001", 3, OrderStatus.Paid);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
    }
}
