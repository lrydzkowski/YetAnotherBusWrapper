using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends a collection with one order followed by null to an enabled best-effort queue.
// Expect: SendAsync throws ArgumentNullException that names index 1 instead of returning Failed, the queue stays empty,
// and no failed send is logged.
internal class T04NullInCollectionToBestEffortQueue : INullMessagesTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => true;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New), null!];

    public void ConfigureQueue(QueueOptions options)
    {
        options.BestEffort = true;
    }
}
