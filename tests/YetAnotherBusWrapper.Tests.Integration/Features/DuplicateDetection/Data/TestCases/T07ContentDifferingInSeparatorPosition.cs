using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends orders "p1-23.5" and "p12-3.5" in two separate SendAsync calls to a queue with a 1 minute duplicate detection
// window. The order IDs differ only in the position of the hyphen.
// Expect: Each send returns Sent with the order ID as the message ID, and both orders stay in the queue.
internal class T07ContentDifferingInSeparatorPosition : IDuplicateDetectionTestCase
{
    public int TestCaseId => 7;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public bool CreateOnStartup => true;

    public bool FailStartupOnProvisioningError => true;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("p1-23.5", 1, OrderStatus.New)],
        [new OrderPlaced("p12-3.5", 2, OrderStatus.New)]
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
    }
}
