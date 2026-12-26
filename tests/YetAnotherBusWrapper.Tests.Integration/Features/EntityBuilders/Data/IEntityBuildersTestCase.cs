using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data;

public interface IEntityBuildersTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<SentOrder> Orders { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
