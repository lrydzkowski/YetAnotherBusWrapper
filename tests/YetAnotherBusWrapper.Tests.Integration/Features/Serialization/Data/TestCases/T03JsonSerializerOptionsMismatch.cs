using System.Text.Json;
using System.Text.Json.Serialization;
using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends a camelCase JSON order directly to the queue while the consumer uses the snake_case_lower naming policy.
// Expect: the order is delivered once without a deserialization error; orderId does not match order_id, so OrderId is
// null, while the single-word quantity and status keep their values.
internal class T03JsonSerializerOptionsMismatch : ISerializationTestCase
{
    private static readonly JsonSerializerOptions CamelCaseJsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public OrderPlaced Message => new("order-003", 8, OrderStatus.Paid);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.ConfigureJsonSerializerOptions(
            options => options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        );
    }

    public ServiceBusMessage CreateRawMessage()
    {
        return new ServiceBusMessage(BinaryData.FromObjectAsJson(Message, CamelCaseJsonSerializerOptions))
        {
            ContentType = "application/json"
        };
    }
}
