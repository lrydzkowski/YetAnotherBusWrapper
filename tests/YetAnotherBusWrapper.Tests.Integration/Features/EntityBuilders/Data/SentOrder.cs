using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data;

public record SentOrder(string? SenderKey, OrderPlaced Order, int ExpectedDeliveryCount);
