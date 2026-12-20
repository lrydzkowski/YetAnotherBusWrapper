using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data.TestCases;

// Starts a disabled queue, then reloads configuration with Enabled set to true before sending one report.
// Expect: The queue stays disabled as read at startup, so no queue is created, the consumer is not started, and
// SendAsync throws InvalidOperationException because the queue is disabled.
internal class T03QueueEnabledAfterStart : IOptionsReloadTestCase
{
    public int TestCaseId => 3;

    public int ExpectedDeliveries => 0;

    public Dictionary<string, string?> GetInitialOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["Enabled"] = "false" };
    }

    public Dictionary<string, string?> GetChangedOptions(TestCaseScope scope)
    {
        return new Dictionary<string, string?> { ["Enabled"] = "true" };
    }
}
