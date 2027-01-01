using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances.Data;

public interface IOptionsInstancesTestCase
{
    int TestCaseId { get; }
    IReadOnlyList<string> SenderLogicalNames { get; }
    OrderPlaced Message { get; }
    void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, OptionsCallbackCounter counter);
}
