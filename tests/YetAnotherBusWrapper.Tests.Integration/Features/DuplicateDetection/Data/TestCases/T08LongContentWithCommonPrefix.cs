using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DuplicateDetection.Data.TestCases;

// Sends two orders whose IDs share the first 128 characters and differ in the last one, and then the first order ID
// again, in three separate SendAsync calls to a queue with a 1 minute duplicate detection window.
// Expect: The first two sends return different hashes as message IDs, the third returns the first hash again, and only
// the first two orders stay in the queue.
internal class T08LongContentWithCommonPrefix : IDuplicateDetectionTestCase
{
    public int TestCaseId => 8;

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public string EntityLogicalName => "orders";

    public string? SubscriptionName => null;

    public bool CreateOnStartup => true;

    public bool FailStartupOnProvisioningError => true;

    public TimeSpan DuplicateDetectionWindow => TimeSpan.FromMinutes(1);

    public IReadOnlyList<IReadOnlyList<OrderPlaced>> SendCalls =>
    [
        [new OrderPlaced(new string('a', 128) + "1", 1, OrderStatus.New)],
        [new OrderPlaced(new string('a', 128) + "2", 2, OrderStatus.New)],
        [new OrderPlaced(new string('a', 128) + "1", 3, OrderStatus.Paid)]
    ];

    public void ConfigureMessage(ServiceBusMessage serviceBusMessage, OrderPlaced message)
    {
        serviceBusMessage.MessageId = MessageIdBuilder.FromContent(message.OrderId);
    }
}
