using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends order-001 and order-002 in session 'order' to a session queue with MaxDeliveryCount 3 whose consumer throws
// only on the first delivery of order-001.
// Expect: Deliveries arrive in the order order-001 (1), order-001 (2), order-002 (1), only the first failure is logged
// as an error, and the queue and dead-letter queue are both empty.
internal class T06SessionConsumerThrowsOnceKeepsOrder : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 6;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => null;

    public TimeSpan? MaxAutoLockRenewalDuration => null;

    public ConsumerFailurePlan FailurePlan => new(1, "order-001");

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 3, OrderStatus.Paid),
        new("order-002", 1, OrderStatus.New)
    ];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 3;

    public int DeadLetteredMessagesToWaitFor => 0;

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
