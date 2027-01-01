using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Sending;

internal sealed partial class MessageSender<TMessage> : IMessageSender<TMessage>, IDisposable, IAsyncDisposable
{
    private readonly IMessageSerializer _applicationSerializer;
    private readonly Action<ServiceBusMessage, TMessage> _configureMessage;
    private readonly EntityKind _entityKind;
    private readonly Func<SenderEntityState> _getEntityState;
    private readonly ILogger<MessageSender<TMessage>> _logger;
    private readonly string _logicalEntityName;
    private readonly Lazy<ServiceBusSender> _sender;

    public MessageSender(
        EntityKind entityKind,
        string logicalEntityName,
        Func<SenderEntityState> getEntityState,
        Func<ServiceBusSender> createSender,
        IMessageSerializer applicationSerializer,
        Action<ServiceBusMessage, TMessage> configureMessage,
        ILogger<MessageSender<TMessage>> logger
    )
    {
        _entityKind = entityKind;
        _logicalEntityName = logicalEntityName;
        _getEntityState = getEntityState;
        _applicationSerializer = applicationSerializer;
        _configureMessage = configureMessage;
        _logger = logger;
        _sender = new Lazy<ServiceBusSender>(createSender);
    }

    public async ValueTask DisposeAsync()
    {
        if (_sender.IsValueCreated)
        {
            await _sender.Value.DisposeAsync();
        }
    }

    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    public Task<SendResult> SendAsync(
        TMessage message,
        SendOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(message);

        return SendAsync([message], options, cancellationToken);
    }

    public async Task<SendResult> SendAsync(
        IReadOnlyCollection<TMessage> messages,
        SendOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(messages);
        EnsureNoMessageIsNull(messages);
        SenderEntityState entityState = _getEntityState();
        if (!entityState.Enabled)
        {
            return HandleDisabledEntity(entityState, messages.Count);
        }

        IMessageSerializer serializer = entityState.MessageSerializer ?? _applicationSerializer;
        SendProgress progress = new();
        try
        {
            await SendMessagesAsync(messages, serializer, options, progress, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (entityState.BestEffort)
        {
            LogSendFailed(
                exception,
                _entityKind.ToLogName(),
                _logicalEntityName,
                progress.SentMessageCount,
                messages.Count
            );

            return progress.ToFailedResult();
        }

        return progress.ToCompletedResult();
    }

    private static void EnsureNoMessageIsNull(IReadOnlyCollection<TMessage> messages)
    {
        int index = 0;
        foreach (TMessage message in messages)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(messages), $"The message at index {index} is null.");
            }

            index++;
        }
    }

    private SendResult HandleDisabledEntity(SenderEntityState entityState, int messageCount)
    {
        if (!entityState.BestEffort)
        {
            throw new InvalidOperationException(
                $"Can't send to {_entityKind.ToLogName()} '{_logicalEntityName}' because it is disabled."
            );
        }

        string entityKind = _entityKind.ToLogName();
        LogSendSkipped(messageCount, entityKind, _logicalEntityName);

        return new SendResult(SendStatus.Skipped, []);
    }

    private async Task SendMessagesAsync(
        IReadOnlyCollection<TMessage> messages,
        IMessageSerializer serializer,
        SendOptions? options,
        SendProgress progress,
        CancellationToken cancellationToken
    )
    {
        if (messages.Count == 0)
        {
            return;
        }

        List<ServiceBusMessage> serviceBusMessages = messages
            .Select(message => CreateServiceBusMessage(message, serializer, options))
            .ToList();
        bool skipOversizedMessages = options?.SkipOversizedMessages ?? false;
        await SendInBatchesAsync(serviceBusMessages, skipOversizedMessages, progress, cancellationToken);
    }

    private ServiceBusMessage CreateServiceBusMessage(
        TMessage message,
        IMessageSerializer serializer,
        SendOptions? options
    )
    {
        ServiceBusMessage serviceBusMessage = serializer.Serialize(message);
        _configureMessage(serviceBusMessage, message);
        if (string.IsNullOrEmpty(serviceBusMessage.MessageId))
        {
            serviceBusMessage.MessageId = Guid.NewGuid().ToString();
        }

        if (options?.ScheduledEnqueueTime is { } scheduledEnqueueTime)
        {
            serviceBusMessage.ScheduledEnqueueTime = scheduledEnqueueTime;
        }

        return serviceBusMessage;
    }

    private async Task SendInBatchesAsync(
        IReadOnlyList<ServiceBusMessage> serviceBusMessages,
        bool skipOversizedMessages,
        SendProgress progress,
        CancellationToken cancellationToken
    )
    {
        List<string> batchMessageIds = [];
        ServiceBusMessageBatch batch = await _sender.Value.CreateMessageBatchAsync(cancellationToken);
        try
        {
            for (int index = 0; index < serviceBusMessages.Count; index++)
            {
                ServiceBusMessage serviceBusMessage = serviceBusMessages[index];
                if (TryAddToBatch(batch, serviceBusMessage, batchMessageIds))
                {
                    continue;
                }

                if (batch.Count > 0)
                {
                    await SendBatchAsync(batch, batchMessageIds, progress, cancellationToken);
                    batchMessageIds.Clear();
                    batch.Dispose();
                    batch = await _sender.Value.CreateMessageBatchAsync(cancellationToken);
                    if (TryAddToBatch(batch, serviceBusMessage, batchMessageIds))
                    {
                        continue;
                    }
                }

                if (!skipOversizedMessages)
                {
                    throw CreateMessageTooLargeException(batch, serviceBusMessage, index);
                }

                SkipOversizedMessage(batch, serviceBusMessage, index, progress);
            }

            if (batch.Count > 0)
            {
                await SendBatchAsync(batch, batchMessageIds, progress, cancellationToken);
            }
        }
        finally
        {
            batch.Dispose();
        }
    }

    private static bool TryAddToBatch(
        ServiceBusMessageBatch batch,
        ServiceBusMessage serviceBusMessage,
        List<string> batchMessageIds
    )
    {
        if (!batch.TryAddMessage(serviceBusMessage))
        {
            return false;
        }

        batchMessageIds.Add(serviceBusMessage.MessageId);

        return true;
    }

    private void SkipOversizedMessage(
        ServiceBusMessageBatch batch,
        ServiceBusMessage serviceBusMessage,
        int index,
        SendProgress progress
    )
    {
        progress.AddOversized(index);
        LogOversizedMessageSkipped(serviceBusMessage.MessageId, index, _logicalEntityName, batch.MaxSizeInBytes);
    }

    private InvalidOperationException CreateMessageTooLargeException(
        ServiceBusMessageBatch batch,
        ServiceBusMessage serviceBusMessage,
        int index
    )
    {
        return new InvalidOperationException(
            $"Message '{serviceBusMessage.MessageId}' at index {index} sent to '{_logicalEntityName}' doesn't fit "
            + $"into an empty batch of {batch.MaxSizeInBytes} bytes. Messages before it may already be sent."
        );
    }

    private async Task SendBatchAsync(
        ServiceBusMessageBatch batch,
        IReadOnlyList<string> batchMessageIds,
        SendProgress progress,
        CancellationToken cancellationToken
    )
    {
        await _sender.Value.SendMessagesAsync(batch, cancellationToken);
        progress.AddSent(batchMessageIds);
        LogBatchSent(batch.Count, _logicalEntityName);
    }

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Sent a batch of {MessageCount} messages to '{LogicalEntityName}'"
    )]
    private partial void LogBatchSent(int messageCount, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message =
            "Skipped message '{MessageId}' at index {MessageIndex} sent to '{LogicalEntityName}' because it doesn't fit into an empty batch of {MaxBatchSizeInBytes} bytes"
    )]
    private partial void LogOversizedMessageSkipped(
        string messageId,
        int messageIndex,
        string logicalEntityName,
        long maxBatchSizeInBytes
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Skipped sending {MessageCount} messages to {EntityKind} '{LogicalEntityName}' because it is disabled"
    )]
    private partial void LogSendSkipped(int messageCount, string entityKind, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message =
            "Failed to send messages to {EntityKind} '{LogicalEntityName}'; {SentMessageCount} of {MessageCount} messages were sent"
    )]
    private partial void LogSendFailed(
        Exception exception,
        string entityKind,
        string logicalEntityName,
        int sentMessageCount,
        int messageCount
    );
}
