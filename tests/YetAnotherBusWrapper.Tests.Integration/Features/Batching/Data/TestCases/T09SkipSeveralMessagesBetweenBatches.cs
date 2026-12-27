using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends seven reports with SkipOversizedMessages on. The third and fourth reports are larger than the 256 KB batch
// limit, and the 120 KB reports around them need several batches.
// Expect: SendAsync returns PartiallySent with five message IDs and oversized indexes 2 and 3, the other five reports
// reach the queue in order in batches of 2, 2 and 1 messages, and an Error log names each skipped message.
internal class T09SkipSeveralMessagesBetweenBatches : IBatchingTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, new string('x', 120 * 1024)),
        new(2, new string('x', 120 * 1024)),
        new(3, new string('x', 300 * 1024)),
        new(4, new string('x', 300 * 1024)),
        new(5, new string('x', 120 * 1024)),
        new(6, new string('x', 120 * 1024)),
        new(7, new string('x', 120 * 1024))
    ];
}
