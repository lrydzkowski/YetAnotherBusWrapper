using Argon;
using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

public record DeadLetteredMessageDto(
    string MessageId,
    string? CorrelationId,
    string Body,
    int DeliveryCount,
    string? DeadLetterReason,
    [property: JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    string? DeadLetterDescription
)
{
    private const string MaxDeliveryCountExceededReason = "MaxDeliveryCountExceeded";

    public static DeadLetteredMessageDto From(ServiceBusReceivedMessage message)
    {
        return new DeadLetteredMessageDto(
            message.MessageId,
            message.CorrelationId,
            message.Body.ToString(),
            message.DeliveryCount,
            message.DeadLetterReason,
            message.DeadLetterReason == MaxDeliveryCountExceededReason ? null : message.DeadLetterErrorDescription
        );
    }
}
