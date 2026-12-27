using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data;

public interface IAdministrationClientFailuresTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<string> ExistingQueues { get; }
    IReadOnlyList<string> ExistingTopics { get; }
    IReadOnlyList<ExistingSubscription> ExistingSubscriptions { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
