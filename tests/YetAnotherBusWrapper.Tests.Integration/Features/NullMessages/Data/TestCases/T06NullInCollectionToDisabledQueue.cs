using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends a collection with one order followed by null to a disabled queue.
// Expect: SendAsync throws ArgumentNullException that names index 1 instead of InvalidOperationException, and the queue
// stays empty.
internal class T06NullInCollectionToDisabledQueue : INullMessagesTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => true;

    public IReadOnlyList<OrderPlaced> Messages => [new("order-001", 1, OrderStatus.New), null!];

    public void ConfigureQueue(QueueOptions options)
    {
        options.Enabled = false;
    }
}
