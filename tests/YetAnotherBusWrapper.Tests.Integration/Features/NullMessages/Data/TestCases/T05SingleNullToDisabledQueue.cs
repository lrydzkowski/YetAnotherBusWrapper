using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends null as a single message to a disabled queue.
// Expect: SendAsync throws ArgumentNullException for the message parameter instead of InvalidOperationException, and
// the queue stays empty.
internal class T05SingleNullToDisabledQueue : INullMessagesTestCase
{
    public int TestCaseId => 5;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => false;

    public IReadOnlyList<OrderPlaced> Messages => [null!];

    public void ConfigureQueue(QueueOptions options)
    {
        options.Enabled = false;
    }
}
