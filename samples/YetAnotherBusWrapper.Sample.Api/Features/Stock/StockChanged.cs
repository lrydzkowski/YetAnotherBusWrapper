namespace YetAnotherBusWrapper.Sample.Api.Features.Stock;

public sealed record StockChanged(string Region, string ProductId, int QuantityChange, StockChangeReason Reason);
