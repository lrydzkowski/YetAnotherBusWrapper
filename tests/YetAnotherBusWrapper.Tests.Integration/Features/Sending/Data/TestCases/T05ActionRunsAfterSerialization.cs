using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order whose configureMessage action copies the serialized content type to an application property and then
// overrides the content type.
// Expect: the queued message has content type application/vnd.order-placed+json and application property
// serializedContentType application/json, so the action runs after serialization.
internal class T05ActionRunsAfterSerialization : ISendingTestCase
{
    public int TestCaseId => 5;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("order-005", 4, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.ApplicationProperties["serializedContentType"] = serviceBusMessage.ContentType;
        serviceBusMessage.ContentType = "application/vnd.order-placed+json";
    }
}
