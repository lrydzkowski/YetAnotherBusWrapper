using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Correlation.Data.TestCases;

// Sends two orders to a queue without setting a correlation ID on the messages.
// Expect: each order is consumed once inside a logging scope with a generated correlation ID, the message ID, logical
// entity name 'orders' and delivery count 1.
internal class T01WithoutMessageCorrelationId : ICorrelationTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 3, OrderStatus.Paid),
        new("order-002", 1, OrderStatus.New)
    ];

    public Action<ServiceBusMessage, OrderPlaced>? ConfigureMessage => null;

    public int DeliveriesToWaitFor => 2;
}
