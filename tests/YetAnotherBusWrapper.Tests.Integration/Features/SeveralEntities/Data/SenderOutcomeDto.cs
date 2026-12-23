using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.SeveralEntities.Data;

internal record SenderOutcomeDto(string? SenderKey, int? SenderInstance, SendOutcomeDto Outcome);
