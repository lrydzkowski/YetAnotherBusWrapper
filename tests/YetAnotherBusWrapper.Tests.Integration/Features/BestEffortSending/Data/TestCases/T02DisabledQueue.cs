using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.BestEffortSending.Data.TestCases;

// Sends one report to a best-effort queue that is disabled and has an empty connection string.
// Expect: SendAsync returns Skipped without throwing, the queue stays empty, and an Information log says sending to the
// disabled queue 'reports' was skipped.
internal class T02DisabledQueue : IBestEffortSendingTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public bool QueueRequiresSession => false;

    public bool TopicExistsBeforeStart => false;

    public bool CancelSend => false;

    public SendOptions? QueueSendOptions => null;

    public IReadOnlyList<ReportGenerated> QueueMessages => [new(1, "report-1")];

    public IReadOnlyList<OrderPlaced> TopicMessages => [];

    public void ConfigureQueue(QueueOptions options)
    {
        options.BestEffort = true;
        options.Enabled = false;
        options.ConnectionString = "";
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.BestEffort = true;
    }
}
