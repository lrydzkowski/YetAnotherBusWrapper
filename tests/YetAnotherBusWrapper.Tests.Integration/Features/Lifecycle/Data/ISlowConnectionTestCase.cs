using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data;

public interface ISlowConnectionTestCase
{
    int TestCaseId { get; }
    TimeSpan ResponseDelayDuringShutdown { get; }
    OrderPlaced Order { get; }
    void RegisterEntity(YetAnotherBusWrapperBuilder builder, TestCaseScope scope);
}
