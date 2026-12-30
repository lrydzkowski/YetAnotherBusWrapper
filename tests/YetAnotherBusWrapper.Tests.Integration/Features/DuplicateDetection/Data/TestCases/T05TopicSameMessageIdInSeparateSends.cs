using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders with the same order ID in two separate SendAsync calls to a topic with a 1 minute duplicate
// detection window and one subscription.
// Expect: Both sends return Sent with message ID "order-001", the topic requires duplicate detection, and only the
// first order reaches the subscription.
internal class T05TopicSameMessageIdInSeparateSends : IDuplicateDetectionTestCase
{
    public int TestCaseId => 5;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => "billing";

    public bool CreateOnStartup => true;

    public bool FailStartupOnProvisioningError => true;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced("order-001", 1, OrderStatus.New)],
        [new OrderPlaced("order-001", 2, OrderStatus.Paid)]
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
    }
}
