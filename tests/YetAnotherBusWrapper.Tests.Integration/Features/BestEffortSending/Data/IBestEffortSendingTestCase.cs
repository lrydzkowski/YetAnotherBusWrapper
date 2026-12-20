using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data;

public interface IBestEffortSendingTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string TopicLogicalName { get; }
    bool QueueExistsBeforeStart { get; }
    bool TopicExistsBeforeStart { get; }
    bool CancelSend { get; }
    IReadOnlyList<ReportGenerated> QueueMessages { get; }
    IReadOnlyList<OrderPlaced> TopicMessages { get; }
    void ConfigureQueue(QueueOptions options);
    void ConfigureTopic(TopicOptions options);
}
