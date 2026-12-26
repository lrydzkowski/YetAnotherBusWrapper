using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends two small reports with the SendAsync extension method that takes a collection and a cancellation token.
// Expect: SendAsync returns Sent with two message IDs, both reports reach the queue, and one sent batch of 2 messages
// is logged.
internal class T13SendWithTokenOnly : IBatchingTestCase
{
    public int TestCaseId => 13;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => true;

    public bool CancelSend => false;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages =>
    [
        new(1, "report-1"),
        new(2, "report-2")
    ];
}
