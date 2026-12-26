using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends three reports to a queue where the second report is larger than the 256 KB batch limit.
// Expect: SendAsync throws InvalidOperationException for the oversized message at index 1, only the first report
// reaches the queue, and one sent batch is logged.
internal class T03OversizedMessageInCollection : IBatchingTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, new string('x', 300 * 1024)),
        new(3, "report-3")
    ];
}
