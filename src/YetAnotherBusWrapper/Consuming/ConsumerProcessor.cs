using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Consuming;

internal sealed partial class ConsumerProcessor : IConsumerProcessor
{
    private readonly Func<ProcessorHandlers, IProcessorAdapter> _createProcessor;
    private readonly IReceivedMessageDispatcher _dispatcher;
    private readonly EntityKind _entityKind;
    private readonly Func<bool> _isEntityEnabled;
    private readonly ILogger<ConsumerProcessor> _logger;
    private readonly string _logicalEntityName;
    private readonly IServiceScopeFactory _scopeFactory;
    private IProcessorAdapter? _processor;

    public ConsumerProcessor(
        EntityKind entityKind,
        string logicalEntityName,
        Func<bool> isEntityEnabled,
        Func<ProcessorHandlers, IProcessorAdapter> createProcessor,
        IReceivedMessageDispatcher dispatcher,
        IServiceScopeFactory scopeFactory,
        ILogger<ConsumerProcessor> logger
    )
    {
        _entityKind = entityKind;
        _logicalEntityName = logicalEntityName;
        _isEntityEnabled = isEntityEnabled;
        _createProcessor = createProcessor;
        _dispatcher = dispatcher;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_isEntityEnabled())
        {
            string entityKind = _entityKind.ToLogName();
            LogConsumerNotStarted(entityKind, _logicalEntityName);

            return;
        }

        _processor ??= _createProcessor(new ProcessorHandlers(DispatchInNewScopeAsync, HandleProcessorErrorAsync));
        await _processor.StartProcessingAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor is null)
        {
            return;
        }

        Task closeTask = CloseProcessorAsync(_processor);
        try
        {
            await closeTask.WaitAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (!closeTask.IsCompleted)
        {
            LogConsumerStillStopping(_entityKind.ToLogName(), _logicalEntityName);
            _ = LogLateCloseFailureAsync(closeTask);
            _processor = null;

            throw;
        }

        _processor = null;
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    public async ValueTask DisposeAsync()
    {
        if (_processor is null)
        {
            return;
        }

        await _processor.DisposeAsync();
        _processor = null;
    }

    private static async Task CloseProcessorAsync(IProcessorAdapter processor)
    {
        await processor.StopProcessingAsync(CancellationToken.None);
        await processor.CloseAsync(CancellationToken.None);
        await processor.DisposeAsync();
    }

    private async Task LogLateCloseFailureAsync(Task closeTask)
    {
        try
        {
            await closeTask;
        }
        catch (Exception exception)
        {
            LogLateCloseFailed(exception, _entityKind.ToLogName(), _logicalEntityName);
        }
    }

    private async Task DispatchInNewScopeAsync(ReceivedMessage message, CancellationToken cancellationToken)
    {
        AsyncServiceScope scope = CreateScope(message.Message.MessageId);
        try
        {
            await _dispatcher.DispatchAsync(scope.ServiceProvider, message, cancellationToken);
        }
        finally
        {
            await DisposeScopeAsync(scope, message.Message.MessageId);
        }
    }

    private AsyncServiceScope CreateScope(string? messageId)
    {
        try
        {
            return _scopeFactory.CreateAsyncScope();
        }
        catch (Exception exception)
        {
            LogScopeCreationFailed(exception, messageId, _logicalEntityName);
            throw;
        }
    }

    private async Task DisposeScopeAsync(AsyncServiceScope scope, string? messageId)
    {
        try
        {
            await scope.DisposeAsync();
        }
        catch (Exception exception)
        {
            LogScopeDisposalFailed(exception, messageId, _logicalEntityName);
            throw;
        }
    }

    private Task HandleProcessorErrorAsync(ProcessErrorEventArgs args)
    {
        if (args.ErrorSource == ServiceBusErrorSource.ProcessMessageCallback)
        {
            return Task.CompletedTask;
        }

        LogProcessorError(
            args.Exception,
            _entityKind.ToLogName(),
            _logicalEntityName,
            args.EntityPath,
            args.ErrorSource
        );

        return Task.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message =
            "Consumer of {EntityKind} '{LogicalEntityName}' was not started because the entity is disabled"
    )]
    private partial void LogConsumerNotStarted(string entityKind, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message =
            "Consumer of {EntityKind} '{LogicalEntityName}' did not stop in time. Shutdown continues without waiting for it"
    )]
    private partial void LogConsumerStillStopping(string entityKind, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message =
            "Consumer of {EntityKind} '{LogicalEntityName}' failed to close after shutdown stopped waiting for it"
    )]
    private partial void LogLateCloseFailed(Exception exception, string entityKind, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message =
            "Failed to create the dependency injection scope of message '{MessageId}' from '{LogicalEntityName}'"
    )]
    private partial void LogScopeCreationFailed(Exception exception, string? messageId, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message =
            "Failed to dispose the dependency injection scope of message '{MessageId}' from '{LogicalEntityName}'"
    )]
    private partial void LogScopeDisposalFailed(Exception exception, string? messageId, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message =
            "Service Bus processor error for {EntityKind} '{LogicalEntityName}' (entity name '{EntityName}', source {ErrorSource})"
    )]
    private partial void LogProcessorError(
        Exception exception,
        string entityKind,
        string logicalEntityName,
        string entityName,
        ServiceBusErrorSource errorSource
    );
}
