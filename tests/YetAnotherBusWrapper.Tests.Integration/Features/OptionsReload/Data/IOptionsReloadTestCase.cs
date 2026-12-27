using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload.Data;

public interface IOptionsReloadTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    IReadOnlyList<string> ExistingQueueLogicalNames { get; }
    ReportGenerated Message { get; }
    int ExpectedDeliveries { get; }

    Dictionary<string, string?> GetInitialOptions(TestCaseScope scope);

    Dictionary<string, string?> GetChangedOptions(TestCaseScope scope);
}
