using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without ConnectionString, and a disabled queue without QueueName that uses it.
// Expect: Host starts without errors because a disabled queue and its namespace skip validation.
internal class T03DisabledQueueWithoutValues : IOptionsValidationTestCase
{
    public int TestCaseId => 3;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddQueue<OrderPlaced>("orders", queue => queue.Options.Configure(options => options.Enabled = false));
    }
}
