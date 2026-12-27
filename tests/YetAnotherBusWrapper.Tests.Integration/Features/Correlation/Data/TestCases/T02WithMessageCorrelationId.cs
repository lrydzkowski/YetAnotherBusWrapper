using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Correlation.Data.TestCases;

// Sends two orders to a queue with the correlation ID set to 'correlation-<orderId>' on each message.
// Expect: each order is consumed once with that correlation ID in the message context and in the logging scope, and the
// queue is empty afterwards.
internal class T02WithMessageCorrelationId : ICorrelationTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 3, OrderStatus.Paid),
        new("order-002", 1, OrderStatus.New)
    ];

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage =>
        (serviceBusMessage, message) => serviceBusMessage.CorrelationId = $"correlation-{message.OrderId}";

    public int DeliveriesToWaitFor => 2;
}
