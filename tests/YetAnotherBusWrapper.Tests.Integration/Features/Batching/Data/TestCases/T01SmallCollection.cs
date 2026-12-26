using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends three small reports to a queue in one SendAsync call.
// Expect: SendAsync returns Sent with three message IDs, all three reports reach the queue, and one sent batch of 3
// messages is logged.
internal class T01SmallCollection : IBatchingTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, "report-2"),
        new(3, "report-3")
    ];
}
