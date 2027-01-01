using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced to a topic whose subscription has a 5-second lock and no lock renewal. On the first delivery,
// the consumer waits for 30 seconds, or until its token is cancelled and 2 more seconds have passed.
// Expect: The lock loss cancels the consumer and is logged once as a warning with the logical name of the subscription.
// The consumer isn't logged as cancelled or failed, and the second delivery succeeds.
internal class T22LockLossCancelsSubscriptionConsumer : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 22;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => "billing";

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => TimeSpan.FromSeconds(5);

    public TimeSpan? MaxAutoLockRenewalDuration => TimeSpan.Zero;

    public ConsumerFailurePlan FailurePlan => new(1, FailAsync: FailAsync);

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
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }

    public void ConfigureSubscription(SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }

    private static async Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        }
        catch (OperationCanceledException)
        {
            await Task.Delay(TimeSpan.FromSeconds(2), CancellationToken.None);
            throw;
        }
    }
}
