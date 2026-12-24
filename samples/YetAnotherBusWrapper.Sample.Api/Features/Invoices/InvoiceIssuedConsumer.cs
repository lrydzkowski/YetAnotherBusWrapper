using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Sample.Api.Features.Received;

namespace YetAnotherBusWrapper.Sample.Api.Features.Invoices;

public sealed partial class InvoiceIssuedConsumer : IMessageConsumer<InvoiceIssued>
{
    private readonly ILogger<InvoiceIssuedConsumer> _logger;
    private readonly ReceivedMessageLog _receivedMessageLog;

    public InvoiceIssuedConsumer(ReceivedMessageLog receivedMessageLog, ILogger<InvoiceIssuedConsumer> logger)
    {
        _receivedMessageLog = receivedMessageLog;
        _logger = logger;
    }

    public Task ConsumeAsync(InvoiceIssued message, MessageContext context, CancellationToken cancellationToken)
    {
        LogInvoiceIssued(message.InvoiceId, message.CustomerId, message.Total);
        _receivedMessageLog.Record(nameof(InvoiceIssuedConsumer), message, context);

        return Task.CompletedTask;
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Invoice '{InvoiceId}' issued to customer '{CustomerId}' with total {Total}"
    )]
    private partial void LogInvoiceIssued(string invoiceId, string customerId, decimal total);
}
