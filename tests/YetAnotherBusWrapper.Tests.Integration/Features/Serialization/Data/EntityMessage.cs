using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data;

public record EntityMessage(string LogicalEntityName, OrderPlaced Message);
