using System.Text.Json;
using System.Text.Json.Serialization;
using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends and consumes one order after ConfigureJsonSerializerOptions sets the snake_case_lower naming policy and a
// string enum converter.
// Expect: the queued body uses snake_case property names with the status as a string, and the delivered order equals
// the sent one.
internal class T01JsonSerializerOptionsRoundTrip : ISerializationTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public OrderPlaced Message => new("order-001", 4, OrderStatus.Paid);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.ConfigureJsonSerializerOptions(
            options =>
            {
                options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
                options.Converters.Add(new JsonStringEnumConverter());
            }
        );
    }

    public ServiceBusMessage? CreateRawMessage()
    {
        return null;
    }
}
