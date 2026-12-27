using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced with session 'order' to a session queue with MaxDeliveryCount 3 whose consumer throws
// DeadLetterException with a reason and no description.
// Expect: The message is delivered once with SessionId 'order', the exception is logged once as an error, no settlement
// error is logged, and the message ends in the dead-letter queue with the reason from the exception and no description.
internal class T08SessionConsumerDeadLetters : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 8;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => null;

    public TimeSpan? MaxAutoLockRenewalDuration => null;

    public ConsumerFailurePlan FailurePlan => new(int.MaxValue, FailAsync: FailAsync);

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 1;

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

    private static Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        throw new DeadLetterException("OrderRejected");
    }
}
