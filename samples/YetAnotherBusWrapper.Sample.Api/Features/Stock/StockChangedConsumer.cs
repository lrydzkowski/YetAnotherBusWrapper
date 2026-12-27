using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Sample.Api.Features.Received;

namespace YetAnotherBusWrapper.Sample.Api.Features.Stock;

public sealed partial class StockChangedConsumer : IMessageConsumer<StockChanged>
{
    private readonly ILogger<StockChangedConsumer> _logger;
    private readonly ReceivedMessageLog _receivedMessageLog;

    public StockChangedConsumer(ReceivedMessageLog receivedMessageLog, ILogger<StockChangedConsumer> logger)
    {
        _receivedMessageLog = receivedMessageLog;
        _logger = logger;
    }

    public Task ConsumeAsync(StockChanged message, MessageContext context, CancellationToken cancellationToken)
    {
        LogStockChanged(message.ProductId, message.Region, message.QuantityChange, message.Reason);
        _receivedMessageLog.Record(nameof(StockChangedConsumer), message, context);

        return Task.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Stock of product '{ProductId}' in region '{Region}' changed by {QuantityChange} ({Reason})"
    )]
    private partial void LogStockChanged(
        string productId,
        string region,
        int quantityChange,
        StockChangeReason reason
    );
}
