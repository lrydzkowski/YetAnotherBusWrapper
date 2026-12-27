using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends two small reports with the SendAsync extension method that takes a collection and a cancellation token, and
// passes an already-cancelled token.
// Expect: SendAsync throws a TaskCanceledException, the queue stays empty, and nothing is logged.
internal class T14CancelledSendWithTokenOnly : IBatchingTestCase
{
    public int TestCaseId => 14;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => true;

    public bool CancelSend => true;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, "report-2")
    ];
}
