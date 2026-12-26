namespace YetAnotherBusWrapper.Abstractions;

public static class MessageSenderExtensions
{
    public static Task<SendResult> SendAsync<TMessage>(
        this IMessageSender<TMessage> sender,
        TMessage message,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.SendAsync(message, options: null, cancellationToken);
    }

    public static Task<SendResult> SendAsync<TMessage>(
        this IMessageSender<TMessage> sender,
        IReadOnlyCollection<TMessage> messages,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(sender);

        return sender.SendAsync(messages, options: null, cancellationToken);
    }
}
