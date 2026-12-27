using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data;

public interface INamespaceTopicDefaultsTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<string> ExistingTopics { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
