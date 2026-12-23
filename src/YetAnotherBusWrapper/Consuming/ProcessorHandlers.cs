using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Consuming;

internal sealed record ProcessorHandlers(
    Func<ReceivedMessage, CancellationToken, Task> ProcessMessageAsync,
    Func<ProcessErrorEventArgs, Task> ProcessErrorAsync
);
