using YetAnotherBusWrapper.Tests.Integration.Common.Context;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data;

public interface IDefaultEntityNamesTestCase
{
    int TestCaseId { get; }
    void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
    IReadOnlyList<DefaultEntityNamesOrder> GetConsumedOrders(TestCaseScope scope);
}
