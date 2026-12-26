using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends two reports with SkipOversizedMessages on, where both are larger than the 256 KB batch limit.
// Expect: SendAsync returns Skipped with no message IDs and oversized indexes 0 and 1, the queue stays empty, an Error
// log names each skipped message, and no sent batch is logged.
internal class T10SkipAllMessages : IBatchingTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, new string('x', 300 * 1024)),
        new(2, new string('x', 300 * 1024))
    ];
}
