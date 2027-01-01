using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends null as a single message to a disabled best-effort queue.
// Expect: SendAsync throws ArgumentNullException for the message parameter instead of returning Skipped, the queue
// stays empty, and no skipped send is logged.
internal class T07SingleNullToDisabledBestEffortQueue : INullMessagesTestCase
{
    public int TestCaseId => 7;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => false;

    public IReadOnlyList<OrderPlaced> Messages => [null!];

    public void ConfigureQueue(QueueOptions options)
    {
        options.BestEffort = true;
        options.Enabled = false;
    }
}
