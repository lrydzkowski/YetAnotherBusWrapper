using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends three reports with SkipOversizedMessages on, where the third report is larger than the 256 KB batch limit.
// Expect: SendAsync returns PartiallySent with two message IDs and oversized index 2, the first and second reports
// reach the queue in order in one batch, and an Error log names the skipped message.
internal class T08SkipLastMessage : IBatchingTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, "report-2"),
        new(3, new string('x', 300 * 1024))
    ];
}
