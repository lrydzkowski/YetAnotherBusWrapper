using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Batching.Data;

public interface IBatchingTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    bool QueueExistsBeforeStart { get; }
    bool SendAsSingleMessage { get; }
    bool SendWithTokenOnly { get; }
    bool CancelSend { get; }
    SendOptions? SendOptions { get; }
    IReadOnlyList<ReportGenerated> Messages { get; }
}
