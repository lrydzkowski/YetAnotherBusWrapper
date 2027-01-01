using Azure.Messaging.ServiceBus;

namespace YetAnotherBusWrapper.Consuming;

internal sealed class ServiceBusSessionProcessorAdapter : IProcessorAdapter
{
    private readonly ProcessorHandlers _handlers;
    private readonly ServiceBusSessionProcessor _processor;
    private readonly TimeProvider _timeProvider;

    public ServiceBusSessionProcessorAdapter(
        ServiceBusSessionProcessor processor,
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

    private async Task ProcessMessageAsync(ProcessSessionMessageEventArgs args)
    {
        CancellationTokenSource lockLostSource = new();
        args.SessionLockLostAsync += _ => lockLostSource.CancelAsync();
        if (args.SessionLockedUntil <= _timeProvider.GetUtcNow())
        {
            await lockLostSource.CancelAsync();
        }

        await _handlers.ProcessMessageAsync(
            new ReceivedMessage(args.Message, args.DeadLetterMessageAsync, lockLostSource.Token),
            args.CancellationToken
        );
    }
}
