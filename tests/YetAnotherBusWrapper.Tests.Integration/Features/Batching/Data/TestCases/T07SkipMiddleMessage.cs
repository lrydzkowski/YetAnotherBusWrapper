using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends three reports with SkipOversizedMessages on, where the second report is larger than the 256 KB batch limit.
// Expect: SendAsync returns PartiallySent with the IDs of the first and third reports and oversized index 1, both
// reports reach the queue in order, and an Error log names the skipped message.
internal class T07SkipMiddleMessage : IBatchingTestCase
{
    public int TestCaseId => 7;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, new string('x', 300 * 1024)),
        new(3, "report-3")
    ];
}
