using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data;

internal record TopicDto(TopicPropertiesDto Topic, List<SubscriptionPropertiesDto> Subscriptions);
