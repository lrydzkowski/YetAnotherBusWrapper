namespace YetAnotherBusWrapper.Sample.Api.Features.Invoices;

public sealed record InvoiceIssued(string InvoiceId, string CustomerId, decimal Total);
