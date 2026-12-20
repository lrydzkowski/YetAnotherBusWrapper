using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a disabled queue without ConnectionString or QueueName.
// Expect: Host starts without errors because a disabled queue skips validation.
internal class T03DisabledQueueWithoutValues : IOptionsValidationTestCase
{
    public int TestCaseId => 3;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders").Configure(options => options.Enabled = false);
    }
}
