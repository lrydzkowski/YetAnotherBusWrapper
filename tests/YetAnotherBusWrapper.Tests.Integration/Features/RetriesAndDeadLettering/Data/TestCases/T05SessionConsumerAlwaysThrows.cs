using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced with session 'order' to a session queue with MaxDeliveryCount 3 whose consumer throws on every
// delivery.
// Expect: The message is delivered 3 times (DeliveryCount 1 to 3) with SessionId 'order', each failure is logged as an
// error with InvalidOperationException, and the message ends in the dead-letter queue with DeliveryCount 3 and reason
// MaxDeliveryCountExceeded.
internal class T05SessionConsumerAlwaysThrows : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 5;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => null;

    public TimeSpan? MaxAutoLockRenewalDuration => null;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Always;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 3;

    public int DeadLetteredMessagesToWaitFor => 1;

    public bool SessionsEnabled => true;

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage => SetSessionId;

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

    private static void SetSessionId(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.SessionId = message.OrderId[..message.OrderId.LastIndexOf('-')];
    }
}
