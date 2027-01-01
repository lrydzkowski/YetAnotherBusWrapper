using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data;

public interface IInstanceSuffixTestCase
{
    int TestCaseId { get; }
    string WebsiteInstanceId { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
