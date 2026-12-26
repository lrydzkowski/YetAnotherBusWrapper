using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends two small reports with SkipOversizedMessages on.
// Expect: SendAsync returns Sent with two message IDs and no oversized indexes, both reports reach the queue, and no
// Error is logged.
internal class T12SkipOptionWithoutOversizedMessages : IBatchingTestCase
{
    public int TestCaseId => 12;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => new() { SkipOversizedMessages = true };

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, "report-2")
    ];
}
