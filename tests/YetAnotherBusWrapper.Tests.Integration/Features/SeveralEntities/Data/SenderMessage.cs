using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data;

public record SenderMessage(string? SenderKey, OrderPlaced Message);
