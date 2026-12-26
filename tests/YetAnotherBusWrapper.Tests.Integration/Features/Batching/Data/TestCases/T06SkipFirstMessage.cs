using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends three reports with SkipOversizedMessages on, where the first report is larger than the 256 KB batch limit.
// Expect: SendAsync returns PartiallySent with two message IDs and oversized index 0, the second and third reports
// reach the queue in order, and an Error log names the skipped message.
internal class T06SkipFirstMessage : IBatchingTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, new string('x', 300 * 1024)),
        new(2, "report-2"),
        new(3, "report-3")
    ];
}
