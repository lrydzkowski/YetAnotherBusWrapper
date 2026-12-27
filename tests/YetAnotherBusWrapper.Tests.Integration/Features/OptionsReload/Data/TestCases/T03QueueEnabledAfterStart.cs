using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data.TestCases;

// Starts a disabled queue, then reloads configuration with Enabled set to true before sending one report.
// Expect: The queue stays disabled as read at startup, so no queue is created, the consumer is not started, and
// SendAsync throws InvalidOperationException because the queue is disabled.
internal class T03QueueEnabledAfterStart : IOptionsReloadTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "reports";

    public IReadOnlyList<string> ExistingQueueLogicalNames => [];

    public ReportGenerated Message => new(1, "report-1");

    public int ExpectedDeliveries => 0;

    public Dictionary<string, string?> GetInitialOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["CreateOnStartup"] = "true", ["Enabled"] = "false" };
    }

    public Dictionary<string, string?> GetChangedOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["Enabled"] = "true" };
    }
}
