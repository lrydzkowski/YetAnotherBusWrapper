using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;

public interface IEntityNameCollisionsTestCase
{
    int TestCaseId { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
