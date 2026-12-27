using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends a single report larger than the 256 KB batch limit to a queue.
// Expect: SendAsync throws InvalidOperationException for the oversized message at index 0, the queue stays empty, and
// nothing is logged.
internal class T04OversizedSingleMessage : IBatchingTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages => [new(1, new string('x', 300 * 1024))];
}
