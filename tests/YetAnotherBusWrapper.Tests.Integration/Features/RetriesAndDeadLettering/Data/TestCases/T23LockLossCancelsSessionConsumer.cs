using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced with a session ID to a session queue with a 5-second lock and no lock renewal. On the first
// delivery, the consumer waits for 30 seconds, or until its token is cancelled and 5 more seconds have passed.
// The second delivery starts in that time, so the host stops before the first delivery ends.
// Expect: The loss of the session lock cancels the consumer and is logged once as a warning. The consumer isn't logged
// as cancelled or failed, although the host is stopping, and the second delivery succeeds.
internal class T23LockLossCancelsSessionConsumer : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 23;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => TimeSpan.FromSeconds(5);

    public TimeSpan? MaxAutoLockRenewalDuration => TimeSpan.Zero;

    public ConsumerFailurePlan FailurePlan => new(1, FailAsync: FailAsync);

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 2;

    public int DeadLetteredMessagesToWaitFor => 0;

    public bool SessionsEnabled => true;

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage =>
        (serviceBusMessage, message) => serviceBusMessage.SessionId = message.OrderId;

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

    private static async Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        }
        catch (OperationCanceledException)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), CancellationToken.None);
            throw;
        }
    }
}
