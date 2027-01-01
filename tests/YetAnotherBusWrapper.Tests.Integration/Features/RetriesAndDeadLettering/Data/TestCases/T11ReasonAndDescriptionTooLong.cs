using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced to a queue whose consumer throws DeadLetterException with a 4,097-character reason and a
// 4,097-character description. The 4,096th character is '1' and the 4,097th is '2'.
// Expect: The message is delivered once and ends in the dead-letter queue with the reason and description cut to 4,096
// characters, so both end with '1'. The warning has the same cut reason and description.
internal class T11ReasonAndDescriptionTooLong : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 11;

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

    private static Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        throw new DeadLetterException($"{new string('r', 4095)}12", $"{new string('d', 4095)}12");
    }
}
