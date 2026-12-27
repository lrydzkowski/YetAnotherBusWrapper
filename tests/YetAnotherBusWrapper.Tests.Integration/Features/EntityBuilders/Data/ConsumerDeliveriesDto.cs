using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data;

internal record ConsumerDeliveriesDto(string Consumer, List<RecordedDelivery<OrderPlaced>> Deliveries);
