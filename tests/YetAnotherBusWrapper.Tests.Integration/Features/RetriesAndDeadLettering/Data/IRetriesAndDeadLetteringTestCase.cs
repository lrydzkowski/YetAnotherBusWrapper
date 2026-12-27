using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data;

public interface IRetriesAndDeadLetteringTestCase
{
    int TestCaseId { get; }
    ConsumerEntityKind EntityKind { get; }
    string EntityLogicalName { get; }
    string? SubscriptionName { get; }
    int MaxDeliveryCount { get; }
    TimeSpan? LockDuration { get; }
    TimeSpan? MaxAutoLockRenewalDuration { get; }
    ConsumerFailurePlan FailurePlan { get; }
    IReadOnlyList<OrderPlaced> Messages { get; }
    IReadOnlyList<RawMessageDto> RawMessages { get; }
    int DeliveriesToWaitFor { get; }
    int DeadLetteredMessagesToWaitFor { get; }
    bool SessionsEnabled { get; }
    Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage { get; }
    void ConfigureBus(YetAnotherBusWrapperBuilder builder);
    void ConfigureQueue(QueueOptions options);
    void ConfigureTopic(TopicOptions options);
    void ConfigureSubscription(SubscriptionOptions options);
}
