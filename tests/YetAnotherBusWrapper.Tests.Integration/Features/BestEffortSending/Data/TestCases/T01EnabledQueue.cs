using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends two reports to an enabled best-effort queue.
// Expect: SendAsync returns Sent with two message IDs, both reports reach the queue, and nothing is thrown.
internal class T01EnabledQueue : IBestEffortSendingTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<ReportGenerated> QueueMessages => [new(1, "report-1"), new(2, "report-2")];
}
