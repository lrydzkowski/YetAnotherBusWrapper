namespace YetAnotherBusWrapper.Consuming;

internal interface IReceivedMessageDispatcher
{
    Task DispatchAsync(
        IServiceProvider serviceProvider,
        ReceivedMessage receivedMessage,
        CancellationToken cancellationToken
    );
}
