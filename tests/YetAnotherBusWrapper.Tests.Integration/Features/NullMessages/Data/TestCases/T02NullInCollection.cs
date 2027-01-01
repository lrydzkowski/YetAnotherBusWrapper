using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends a collection with one order followed by null to an enabled queue.
// Expect: SendAsync throws ArgumentNullException that names index 1, the queue stays empty, and no send is logged.
internal class T02NullInCollection : INullMessagesTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => true;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New), null!];

    public void ConfigureQueue(QueueOptions options)
    {
    }
}
