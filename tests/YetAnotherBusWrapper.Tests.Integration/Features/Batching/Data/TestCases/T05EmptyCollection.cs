using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends an empty collection of reports to a queue.
// Expect: SendAsync returns Sent with no message IDs, the queue stays empty, and nothing is logged.
internal class T05EmptyCollection : IBatchingTestCase
{
    public int TestCaseId => 5;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages => [];
}
