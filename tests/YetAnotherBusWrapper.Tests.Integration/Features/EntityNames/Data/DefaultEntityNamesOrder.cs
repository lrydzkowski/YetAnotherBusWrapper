using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;

public record DefaultEntityNamesOrder(string SenderKey, OrderPlaced Order);
