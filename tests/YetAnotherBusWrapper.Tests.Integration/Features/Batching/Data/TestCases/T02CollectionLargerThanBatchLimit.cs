using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data.TestCases;

// Sends five 120 KB reports to a queue, so the collection is larger than the 256 KB batch limit.
// Expect: SendAsync returns Sent with five message IDs, all five reports reach the queue, and three sent batches of 2,
// 2 and 1 messages are logged.
internal class T02CollectionLargerThanBatchLimit : IBatchingTestCase
{
    private const int ContentLength = 120 * 1024;

    public int TestCaseId => 2;

    public string QueueLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public bool SendAsSingleMessage => false;

    public bool SendWithTokenOnly => false;

    public bool CancelSend => false;

    public SendOptions? SendOptions => null;

    public IReadOnlyList<ReportGenerated> Messages =>
        Enumerable.Range(1, 5).Select(number => new ReportGenerated(number, new string('x', ContentLength))).ToList();
}
