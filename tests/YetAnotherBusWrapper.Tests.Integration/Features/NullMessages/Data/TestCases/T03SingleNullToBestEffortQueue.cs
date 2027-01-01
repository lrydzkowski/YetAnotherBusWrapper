using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.NullMessages.Data.TestCases;

// Sends null as a single message to an enabled best-effort queue.
// Expect: SendAsync throws ArgumentNullException for the message parameter instead of returning Failed, the queue stays
// empty, and no failed send is logged.
internal class T03SingleNullToBestEffortQueue : INullMessagesTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsCollection => false;

    public IReadOnlyList<OrderPlaced> Messages => [null!];

    public void ConfigureQueue(QueueOptions options)
    {
        options.BestEffort = true;
    }
}
