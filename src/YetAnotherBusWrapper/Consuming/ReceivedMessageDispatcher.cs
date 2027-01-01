using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Consuming;

internal sealed partial class ReceivedMessageDispatcher<TMessage> : IReceivedMessageDispatcher
{
    private const int MaxDeadLetterTextLength = 4096;

    private readonly IMessageSerializer _applicationSerializer;
    private readonly Type _consumerType;
    private readonly Func<IMessageSerializer?> _getEntitySerializer;
    private readonly ILogger<ReceivedMessageDispatcher<TMessage>> _logger;
    private readonly string _logicalEntityName;

    public ReceivedMessageDispatcher(
        Type consumerType,
        string logicalEntityName,
        Func<IMessageSerializer?> getEntitySerializer,
        IMessageSerializer applicationSerializer,
        ILogger<ReceivedMessageDispatcher<TMessage>> logger
    )
    {
        _logicalEntityName = logicalEntityName;
        _consumerType = consumerType;
        _getEntitySerializer = getEntitySerializer;
        _applicationSerializer = applicationSerializer;
        _logger = logger;
    }

    public async Task DispatchAsync(
        IServiceProvider serviceProvider,
        ReceivedMessage receivedMessage,
        CancellationToken cancellationToken
    )
    {
        ServiceBusReceivedMessage message = receivedMessage.Message;
        string correlationId = GetCorrelationId(message);
        using IDisposable? loggingScope = BeginMessageLoggingScope(message, correlationId);
        bool isThrownByConsumer = false;
        try
        {
            TMessage deserializedMessage = Deserialize(message);
            MessageContext context = CreateContext(message, correlationId);
            isThrownByConsumer = true;
            await ConsumeAsync(
                serviceProvider,
                deserializedMessage,
                context,
                receivedMessage.LockLostToken,
                cancellationToken
            );
        }
        catch (DeadLetterException exception)
        {
            await DeadLetterAsync(receivedMessage, exception, isThrownByConsumer);
        }
    }

    private static string GetCorrelationId(ServiceBusReceivedMessage message)
    {
        return string.IsNullOrEmpty(message.CorrelationId) ? Guid.NewGuid().ToString() : message.CorrelationId;
    }

    private IDisposable? BeginMessageLoggingScope(ServiceBusReceivedMessage message, string correlationId)
    {
        return _logger.BeginScope(
            "CorrelationId: {CorrelationId}, MessageId: {MessageId}, LogicalEntityName: {LogicalEntityName}, DeliveryCount: {DeliveryCount}",
            correlationId,
            message.MessageId,
            _logicalEntityName,
            message.DeliveryCount
        );
    }

    private TMessage Deserialize(ServiceBusReceivedMessage message)
    {
        try
        {
            IMessageSerializer serializer = _getEntitySerializer() ?? _applicationSerializer;

            return serializer.Deserialize<TMessage>(message);
        }
        catch (Exception exception)
        {
            LogDeserializationFailed(exception, message.MessageId, _logicalEntityName, typeof(TMessage).FullName);
            throw;
        }
    }

    private static MessageContext CreateContext(ServiceBusReceivedMessage message, string correlationId)
    {
        return new MessageContext
        {
            MessageId = message.MessageId,
            CorrelationId = correlationId,
            DeliveryCount = message.DeliveryCount,
            SessionId = message.SessionId,
            EnqueuedTime = message.EnqueuedTime,
            ApplicationProperties = message.ApplicationProperties
        };
    }

    private async Task ConsumeAsync(
        IServiceProvider serviceProvider,
        TMessage message,
        MessageContext context,
        CancellationToken lockLostToken,
        CancellationToken stoppingToken
    )
    {
        using CancellationTokenSource consumerSource = CancellationTokenSource.CreateLinkedTokenSource(
            stoppingToken,
            lockLostToken
        );
        bool cancelledByLockLoss = false;
        await using CancellationTokenRegistration lockLossRegistration = lockLostToken.Register(
            () =>
            {
                cancelledByLockLoss = !stoppingToken.IsCancellationRequested;
                LogLockLost(context.MessageId, _logicalEntityName);
            }
        );
        try
        {
            IMessageConsumer<TMessage> consumer =
                (IMessageConsumer<TMessage>)serviceProvider.GetRequiredService(_consumerType);
            await consumer.ConsumeAsync(message, context, consumerSource.Token);
        }
        catch (OperationCanceledException) when (consumerSource.IsCancellationRequested)
        {
            if (!cancelledByLockLoss)
            {
                LogConsumerCancelled(_consumerType.FullName, context.MessageId, _logicalEntityName);
            }

            throw;
        }
        catch (Exception exception) when (exception is not DeadLetterException)
        {
            LogConsumerFailed(exception, _consumerType.FullName, context.MessageId, _logicalEntityName);
            throw;
        }
    }

    private async Task DeadLetterAsync(
        ReceivedMessage receivedMessage,
        DeadLetterException exception,
        bool isThrownByConsumer
    )
    {
        string? messageId = receivedMessage.Message.MessageId;
        string reason = exception.Reason.Truncate(MaxDeadLetterTextLength);
        string? description = exception.Description?.Truncate(MaxDeadLetterTextLength);
        try
        {
            await receivedMessage.DeadLetterAsync(reason, description, CancellationToken.None);
        }
        catch (Exception deadLetteringException)
        {
            if (isThrownByConsumer)
            {
                LogConsumerFailed(exception, _consumerType.FullName, messageId, _logicalEntityName);
            }

            LogDeadLetteringFailed(deadLetteringException, messageId, _logicalEntityName, reason);
            throw;
        }

        LogDeadLettered(exception, messageId, _logicalEntityName, reason, description);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message =
            "Consumer '{ConsumerType}' was cancelled while handling message '{MessageId}' from '{LogicalEntityName}'"
    )]
    private partial void LogConsumerCancelled(string? consumerType, string? messageId, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Lost the lock of message '{MessageId}' from '{LogicalEntityName}' before its consumer finished"
    )]
    private partial void LogLockLost(string? messageId, string logicalEntityName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Failed to deserialize message '{MessageId}' from '{LogicalEntityName}' as '{MessageType}'"
    )]
    private partial void LogDeserializationFailed(
        Exception exception,
        string? messageId,
        string logicalEntityName,
        string? messageType
    );

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Consumer '{ConsumerType}' failed to handle message '{MessageId}' from '{LogicalEntityName}'"
    )]
    private partial void LogConsumerFailed(
        Exception exception,
        string? consumerType,
        string? messageId,
        string logicalEntityName
    );

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message =
            "Dead-lettered message '{MessageId}' from '{LogicalEntityName}' with reason '{Reason}' and description '{Description}'"
    )]
    private partial void LogDeadLettered(
        Exception exception,
        string? messageId,
        string logicalEntityName,
        string reason,
        string? description
    );

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Failed to dead-letter message '{MessageId}' from '{LogicalEntityName}' with reason '{Reason}'"
    )]
    private partial void LogDeadLetteringFailed(
        Exception exception,
        string? messageId,
        string logicalEntityName,
        string reason
    );
}
