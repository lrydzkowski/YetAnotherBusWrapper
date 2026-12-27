using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Provisioning;

namespace YetAnotherBusWrapper.Consuming;

internal sealed partial class YetAnotherBusWrapperHostedService : IHostedService, IDisposable, IAsyncDisposable
{
    private readonly EntityNameCollisionValidator _entityNameCollisionValidator;
    private readonly SemaphoreSlim _lifecycleLock = new(1, 1);
    private readonly ILogger<YetAnotherBusWrapperHostedService> _logger;
    private readonly IReadOnlyList<IConsumerProcessor> _processors;
    private readonly QueueProvisioner _queueProvisioner;
    private readonly IOptions<ShutdownOptions> _shutdownOptions;
    private readonly StartupEntityLogger _startupEntityLogger;
    private readonly SubscriptionProvisioner _subscriptionProvisioner;
    private readonly TopicProvisioner _topicProvisioner;
    private readonly UsedNamespaceValidator _usedNamespaceValidator;
    private bool _isDisposed;
    private bool _isStarted;

    public YetAnotherBusWrapperHostedService(
        QueueProvisioner queueProvisioner,
        TopicProvisioner topicProvisioner,
        SubscriptionProvisioner subscriptionProvisioner,
        IEnumerable<IConsumerProcessor> processors,
        UsedNamespaceValidator usedNamespaceValidator,
        EntityNameCollisionValidator entityNameCollisionValidator,
        StartupEntityLogger startupEntityLogger,
        IOptions<ShutdownOptions> shutdownOptions,
        ILogger<YetAnotherBusWrapperHostedService> logger
    )
    {
        _queueProvisioner = queueProvisioner;
        _topicProvisioner = topicProvisioner;
        _subscriptionProvisioner = subscriptionProvisioner;
        _processors = processors.ToList();
        _usedNamespaceValidator = usedNamespaceValidator;
        _entityNameCollisionValidator = entityNameCollisionValidator;
        _startupEntityLogger = startupEntityLogger;
        _shutdownOptions = shutdownOptions;
        _logger = logger;
    }

    public async ValueTask DisposeAsync()
    {
        await _lifecycleLock.WaitAsync();
        try
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            await DisposeConsumersAsync();
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _lifecycleLock.WaitAsync(cancellationToken);
        try
        {
            if (_isStarted || _isDisposed)
            {
                return;
            }

            _usedNamespaceValidator.EnsureUsedNamespacesAreValid();
            _startupEntityLogger.ResolveAndLogEnabledEntities();
            _entityNameCollisionValidator.EnsureEntityNamesAreUnique();
            try
            {
                await ProvisionEntitiesAsync(cancellationToken);
                await StartConsumersAsync(cancellationToken);
            }
            catch
            {
                await RollBackStartupAsync();
                throw;
            }

            _isStarted = true;
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _lifecycleLock.WaitAsync(CancellationToken.None);
        try
        {
            if (!_isStarted || _isDisposed)
            {
                return;
            }

            _isStarted = false;
            await StopConsumersAndDeleteEntitiesAsync();
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    private async Task ProvisionEntitiesAsync(CancellationToken cancellationToken)
    {
        await _queueProvisioner.CreateQueuesAsync(cancellationToken);
        await _topicProvisioner.CreateTopicsAsync(cancellationToken);
        await _subscriptionProvisioner.CreateSubscriptionsAsync(cancellationToken);
    }

    private async Task StartConsumersAsync(CancellationToken cancellationToken)
    {
        foreach (IConsumerProcessor processor in _processors)
        {
            await processor.StartAsync(cancellationToken);
        }
    }

    private async Task RollBackStartupAsync()
    {
        try
        {
            await StopConsumersAndDeleteEntitiesAsync();
        }
        catch (Exception exception)
        {
            LogStartupRollbackFailed(exception);
        }
    }

    private async Task StopConsumersAndDeleteEntitiesAsync()
    {
        try
        {
            await StopConsumersAsync(_shutdownOptions.Value.ConsumerStopTimeout);
        }
        finally
        {
            await DeleteEntitiesAsync(_shutdownOptions.Value.EntityDeletionTimeout);
        }
    }

    private async Task StopConsumersAsync(TimeSpan timeout)
    {
        using CancellationTokenSource timeoutSource = new(timeout);
        CancellationToken cancellationToken = timeoutSource.Token;
        Task stopTask = Task.WhenAll(_processors.Select(processor => processor.StopAsync(cancellationToken)));
        try
        {
            await stopTask;
        }
        catch (Exception) when (stopTask.Exception is { InnerExceptions.Count: > 1 } stopExceptions)
        {
            throw new AggregateException("More than one consumer failed to stop.", stopExceptions.InnerExceptions);
        }
        catch (OperationCanceledException exception) when (timeoutSource.IsCancellationRequested)
        {
            throw new TimeoutException($"Consumers did not stop within {timeout}.", exception);
        }
    }

    private async Task DeleteEntitiesAsync(TimeSpan timeout)
    {
        using CancellationTokenSource timeoutSource = new(timeout);
        CancellationToken cancellationToken = timeoutSource.Token;
        await _subscriptionProvisioner.DeleteSubscriptionsAsync(cancellationToken);
        await _topicProvisioner.DeleteTopicsAsync(cancellationToken);
        await _queueProvisioner.DeleteQueuesAsync(cancellationToken);
    }

    private async Task DisposeConsumersAsync()
    {
        foreach (IConsumerProcessor processor in _processors)
        {
            await processor.DisposeAsync();
        }
    }

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Failed to roll back startup. The original startup error is rethrown"
    )]
    private partial void LogStartupRollbackFailed(Exception exception);
}
