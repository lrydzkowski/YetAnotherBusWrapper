using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Consuming;

internal sealed class ServiceBusProcessorAdapter : IProcessorAdapter
{
    private readonly ProcessorHandlers _handlers;
    private readonly ServiceBusProcessor _processor;
    private readonly TimeProvider _timeProvider;

    public ServiceBusProcessorAdapter(
        ServiceBusProcessor processor,
        ProcessorHandlers handlers,
        TimeProvider timeProvider
    )
    {
        _processor = processor;
        _handlers = handlers;
        _timeProvider = timeProvider;
        _processor.ProcessMessageAsync += ProcessMessageAsync;
        _processor.ProcessErrorAsync += handlers.ProcessErrorAsync;
    }

    public Task StartProcessingAsync(CancellationToken cancellationToken)
    {
        return _processor.StartProcessingAsync(cancellationToken);
    }

    public Task StopProcessingAsync(CancellationToken cancellationToken)
    {
        return _processor.StopProcessingAsync(cancellationToken);
    }

    public Task CloseAsync(CancellationToken cancellationToken)
    {
        return _processor.CloseAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _processor.DisposeAsync();
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        CancellationTokenSource lockLostSource = new();
        args.MessageLockLostAsync += _ => lockLostSource.CancelAsync();
        if (args.Message.LockedUntil <= _timeProvider.GetUtcNow())
        {
            await lockLostSource.CancelAsync();
        }

        await _handlers.ProcessMessageAsync(
            new ReceivedMessage(args.Message, args.DeadLetterMessageAsync, lockLostSource.Token),
            args.CancellationToken
        );
    }
}
