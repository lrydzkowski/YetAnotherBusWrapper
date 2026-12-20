using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data.TestCases;

// Sends one OrderPlaced to a queue with MaxDeliveryCount 3 whose consumer throws on every delivery.
// Expect: The message is delivered 3 times (DeliveryCount 1 to 3) to a new consumer instance each time, each failure is
// logged as an error with InvalidOperationException, and the message ends in the dead-letter queue with DeliveryCount 3
// and reason MaxDeliveryCountExceeded.
internal class T01ConsumerAlwaysThrows : IRetriesAndDeadLetteringTestCase
{
    public int TestCaseId => 1;

    public int MaxDeliveryCount => 3;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Always;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public IReadOnlyList<RawMessageDto> RawMessages => [];

    public int DeliveriesToWaitFor => 3;

    public int DeadLetteredMessagesToWaitFor => 1;
}
