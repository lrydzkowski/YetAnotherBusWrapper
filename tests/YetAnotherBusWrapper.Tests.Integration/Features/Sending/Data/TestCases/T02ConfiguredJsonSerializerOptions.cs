using System.Text.Json;
using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Sending.Data.TestCases;

// Sends one order after ConfigureJsonSerializerOptions sets the snake_case_lower naming policy.
// Expect: the queued application/json message body uses snake_case property names such as order_id.
internal class T02ConfiguredJsonSerializerOptions : ISendingTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public OrderPlaced Message => new("order-002", 5, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.ConfigureJsonSerializerOptions(
            options => options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        );
    }

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
    }
}
