using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends one report larger than the 256 KB batch limit through the single-message SendAsync with SkipOversizedMessages
// on.
// Expect: SendAsync returns Skipped with no message IDs and oversized index 0, the queue stays empty, and an Error log
// names the skipped message.
internal class T11SkipSingleMessage : IBatchingTestCase
{
    public int TestCaseId => 11;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => true;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, new string('x', 300 * 1024))
    ];
}
