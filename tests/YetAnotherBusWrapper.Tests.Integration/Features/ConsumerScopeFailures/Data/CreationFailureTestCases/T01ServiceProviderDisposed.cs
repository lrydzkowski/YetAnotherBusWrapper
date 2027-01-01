using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.CreationFailureTestCases;

// Sends one order to a queue with MaxDeliveryCount 2 while the service provider is being disposed and the processor
// still runs, so no scope can be created.
// Expect: each of the 2 deliveries logs one error with the exception, the message ID, and the logical entity name, and
// the order ends in the dead-letter queue with reason MaxDeliveryCountExceeded without reaching the consumer.
internal class T01ServiceProviderDisposed : IScopeCreationFailuresTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 2;

    public string MessageId => "message-001";

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public int DeadLetteredMessagesToWaitFor => 1;
}
