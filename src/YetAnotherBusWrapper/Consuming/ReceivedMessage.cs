using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Consuming;

internal delegate Task DeadLetterMessageHandler(
    ServiceBusReceivedMessage message,
    string reason,
    string? description,
    CancellationToken cancellationToken
);

internal sealed record ReceivedMessage(
    ServiceBusReceivedMessage Message,
    DeadLetterMessageHandler DeadLetterHandler,
    CancellationToken LockLostToken
)
{
    public Task DeadLetterAsync(string reason, string? description, CancellationToken cancellationToken)
    {
        return DeadLetterHandler(Message, reason, description, cancellationToken);
    }
}
