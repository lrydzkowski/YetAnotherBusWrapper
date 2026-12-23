using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Models;

internal record EntityMessagesDto(string EntityName, List<PeekedMessageDto> Messages);
