using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data;

internal record OrderOutcomeDto(string? SenderKey, SendOutcomeDto Outcome);
