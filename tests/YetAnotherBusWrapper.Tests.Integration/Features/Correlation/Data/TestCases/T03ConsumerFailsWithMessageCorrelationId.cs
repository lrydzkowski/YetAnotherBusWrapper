using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Correlation.Data.TestCases;

// Sends one order with correlation ID 'correlation-order-001' to a queue whose consumer fails on the first delivery.
// Expect: the order is delivered twice, the consumer failure log (InvalidOperationException) and both consumer logs
// carry the same correlation ID scope with the matching delivery count, and the queue is empty afterwards.
internal class T03ConsumerFailsWithMessageCorrelationId : ICorrelationTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public ConsumerFailurePlan FailurePlan => new(1);

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 3, OrderStatus.Paid)];

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage =>
        (serviceBusMessage, message) => serviceBusMessage.CorrelationId = $"correlation-{message.OrderId}";

    public int DeliveriesToWaitFor => 2;
}
