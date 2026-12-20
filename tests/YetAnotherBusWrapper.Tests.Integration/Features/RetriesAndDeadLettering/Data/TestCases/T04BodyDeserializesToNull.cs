using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends a raw message with body 'null' to a queue with MaxDeliveryCount 2 and a consumer that never throws.
// Expect: The consumer is never called, each of the 2 deliveries logs a deserialization error with
// InvalidOperationException, and the message ends in the dead-letter queue with DeliveryCount 2 and reason
// MaxDeliveryCountExceeded.
internal class T04BodyDeserializesToNull : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 4;

    public int MaxDeliveryCount => 2;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public IReadOnlyList<OrderPlaced> Messages => [];

    public IReadOnlyList<RawMessageDto> RawMessages => [new("raw-001", "null")];

    public int DeliveriesToWaitFor => 0;

    public int DeadLetteredMessagesToWaitFor => 1;
}
