using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data;

internal record EntityMessagesDto(string EntityName, List<PeekedMessageDto> Messages);
