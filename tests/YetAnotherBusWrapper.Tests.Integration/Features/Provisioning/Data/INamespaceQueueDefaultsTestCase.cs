using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data;

public interface INamespaceQueueDefaultsTestCase
{
    int TestCaseId { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
