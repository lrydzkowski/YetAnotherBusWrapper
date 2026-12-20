using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends one report to an enabled best-effort queue with an already-cancelled token.
// Expect: SendAsync throws an OperationCanceledException instead of returning Failed, no "Failed to send" error is
// logged, and the queue stays empty.
internal class T06CancelledSendToBestEffortQueue : IBestEffortSendingTestCase
{
    public int TestCaseId => 6;

    public bool CancelSend => true;

    public IReadOnlyList<ReportGenerated> QueueMessages => [new(1, "report-1")];
}
