using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends one report to a best-effort queue that does not exist in the emulator.
// Expect: SendAsync returns Failed with no message IDs instead of throwing, and an Error log says 0 of 1 messages were
// sent to queue 'reports'.
internal class T04MissingQueue : IBestEffortSendingTestCase
{
    public int TestCaseId => 4;

    public bool QueueExists => false;

    public IReadOnlyList<ReportGenerated> QueueMessages => [new(1, "report-1")];
}
