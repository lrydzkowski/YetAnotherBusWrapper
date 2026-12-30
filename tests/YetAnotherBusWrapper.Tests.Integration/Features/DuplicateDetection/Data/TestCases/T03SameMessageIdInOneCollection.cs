using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends "order-001", "order-002" and "order-001" again in one SendAsync call to a queue with a 1 minute duplicate
// detection window.
// Expect: One batch of 3 messages is sent with message IDs "order-001", "order-002", "order-001", and the queue keeps
// only the first two orders because the third message repeats the ID of the first one.
internal class T03SameMessageIdInOneCollection : IDuplicateDetectionTestCase
{
    public int TestCaseId => 3;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public bool CreateOnStartup => true;

    public bool FailStartupOnProvisioningError => true;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [
            new OrderPlaced("order-001", 1, OrderStatus.New),
            new OrderPlaced("order-002", 2, OrderStatus.New),
            new OrderPlaced("order-001", 3, OrderStatus.Paid)
        ]
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
    }
}
