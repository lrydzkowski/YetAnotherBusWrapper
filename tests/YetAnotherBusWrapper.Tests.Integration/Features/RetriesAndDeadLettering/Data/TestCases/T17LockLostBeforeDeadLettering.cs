using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced to a queue with a 5-second lock and no lock renewal. The consumer throws DeadLetterException on
// every delivery, but ignores its cancellation token and holds the first delivery for 7 seconds, so its lock is lost.
// Expect: The message is delivered 2 times. The first delivery logs a warning about the lost lock, an error with the
// exception of the consumer, and an error about the failed dead-lettering with the reason, but not that the message was
// dead-lettered. The second logs only the dead-letter warning, and the message ends in the dead-letter queue with the
// reason and description from the exception.
internal class T17LockLostBeforeDeadLettering : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 17;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public int MaxDeliveryCount => 3;

    public TimeSpan? LockDuration => TimeSpan.FromSeconds(5);

    public TimeSpan? MaxAutoLockRenewalDuration => TimeSpan.Zero;

    public ConsumerFailurePlan FailurePlan => new(int.MaxValue, FailAsync: FailAsync);

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 2;

    public int DeadLetteredMessagesToWaitFor => 1;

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

    private static async Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        if (context.DeliveryCount == 1)
        {
            await Task.Delay(TimeSpan.FromSeconds(7), CancellationToken.None);
        }

        throw new DeadLetterException("OrderRejected", "The order can't be processed.");
    }
}
