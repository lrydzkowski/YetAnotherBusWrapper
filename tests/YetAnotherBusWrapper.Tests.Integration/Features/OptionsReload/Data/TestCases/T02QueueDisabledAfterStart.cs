using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data.TestCases;

// Starts an enabled queue, then reloads configuration with Enabled set to false before sending one report.
// Expect: The queue stays enabled as read at startup, so SendAsync returns Sent, the consumer receives the report, and
// the queue still exists after stop.
internal class T02QueueDisabledAfterStart : IOptionsReloadTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "reports";

    public IReadOnlyList<string> ExistingQueueLogicalNames => [];

    public ReportGenerated Message => new(1, "report-1");

    public int ExpectedDeliveries => 1;

    public Dictionary<string, string?> GetInitialOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["CreateOnStartup"] = "true" };
    }

    public Dictionary<string, string?> GetChangedOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["Enabled"] = "false" };
    }
}
