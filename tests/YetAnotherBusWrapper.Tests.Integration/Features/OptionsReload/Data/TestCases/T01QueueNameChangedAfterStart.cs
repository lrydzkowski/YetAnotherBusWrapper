using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data.TestCases;

// Starts a queue with DeleteOnShutdown enabled, then reloads configuration to point QueueName at another existing queue
// before sending one report.
// Expect: The sender and consumer keep using the queue name read at startup, so the report is sent to and delivered
// from the original queue, and only that queue is deleted on shutdown while the renamed queue remains.
internal class T01QueueNameChangedAfterStart : IOptionsReloadTestCase
{
    private const string RenamedQueueName = "renamed";

    public int TestCaseId => 1;

    public string QueueLogicalName => "reports";

    public IReadOnlyList<string> ExistingQueueLogicalNames => [RenamedQueueName];

    public ReportGenerated Message => new(1, "report-1");

    public int ExpectedDeliveries => 1;

    public Dictionary<string, string?> GetInitialOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["CreateOnStartup"] = "true", ["DeleteOnShutdown"] = "true" };
    }

    public Dictionary<string, string?> GetChangedOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["QueueName"] = scope.GetQueueName(RenamedQueueName) };
    }
}
