using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced to a queue with MaxDeliveryCount 3 whose consumer throws only on the first delivery.
// Expect: The message is delivered twice, the first failure is logged as an error, the second delivery succeeds, and
// the queue and dead-letter queue are both empty.
internal class T02ConsumerThrowsOnce : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 2;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => null;

    public TimeSpan? MaxAutoLockRenewalDuration => null;

    public ConsumerFailurePlan FailurePlan => new(1);

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 2;

    public int DeadLetteredMessagesToWaitFor => 0;

    public bool SessionsEnabled => false;

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage => null;

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }

    public void ConfigureTopic(TopicOptions options)
    {
    }

    public void ConfigureSubscription(SubscriptionOptions options)
    {
    }
}
