using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends a raw message with a truncated JSON body to a queue with MaxDeliveryCount 2 and a consumer that never throws.
// Expect: The consumer is never called, each of the 2 deliveries logs a deserialization error with JsonException, and
// the message ends in the dead-letter queue with DeliveryCount 2 and reason MaxDeliveryCountExceeded.
internal class T03BodyIsNotValidJson : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 2;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public IReadOnlyList<OrderPlaced> Messages => [];

    public IReadOnlyList<RawMessageDto> RawMessages => [new("raw-001", "{\"OrderId\": \"order-001\", ")];

    public int DeliveriesToWaitFor => 0;

    public int DeadLetteredMessagesToWaitFor => 1;

    public bool SessionsEnabled => false;

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage => null;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }
}
