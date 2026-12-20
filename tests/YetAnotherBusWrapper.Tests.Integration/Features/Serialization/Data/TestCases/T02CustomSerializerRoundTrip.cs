using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data.TestCases;

// Sends and consumes one order after UseMessageSerializer replaces the JSON serializer with EnvelopeMessageSerializer.
// Expect: the queued message has content type application/vnd.envelope+json and a payload envelope body, and the
// delivered order equals the sent one.
internal class T02CustomSerializerRoundTrip : ISerializationTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public OrderPlaced Message => new("order-002", 6, OrderStatus.New);

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
        builder.UseMessageSerializer<EnvelopeMessageSerializer>();
    }

    public ServiceBusMessage? CreateRawMessage()
    {
        return null;
    }
}
