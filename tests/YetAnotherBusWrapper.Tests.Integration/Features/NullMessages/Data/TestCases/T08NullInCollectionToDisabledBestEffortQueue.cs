using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends a collection with one order followed by null to a disabled best-effort queue.
// Expect: SendAsync throws ArgumentNullException that names index 1 instead of returning Skipped, the queue stays
// empty, and no skipped send is logged.
internal class T08NullInCollectionToDisabledBestEffortQueue : INullMessagesTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => true;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New), null!];

    public void ConfigureQueue(QueueOptions options)
    {
        options.BestEffort = true;
        options.Enabled = false;
    }
}
