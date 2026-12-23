using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced to a queue whose consumer waits until the processor is stopping and then throws
// DeadLetterException.
// Expect: The message is delivered once, the exception is logged once as an error, no settlement error is logged, and
// the message ends in the dead-letter queue with the reason and description from the exception.
internal class T12ConsumerDeadLettersWhileStopping : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 12;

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

    private static async Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        TaskCompletionSource stopping = new(TaskCreationOptions.RunContinuationsAsynchronously);
        await using CancellationTokenRegistration registration = cancellationToken.Register(stopping.SetResult);
        await stopping.Task;

        throw new DeadLetterException("OrderRejected", "The order can't be processed.");
    }
}
