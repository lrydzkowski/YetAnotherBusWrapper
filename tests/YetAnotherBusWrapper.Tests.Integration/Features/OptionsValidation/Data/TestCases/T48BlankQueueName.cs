using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue whose QueueName is an empty string.
// Expect: Host start fails with OptionsValidationException saying queue 'orders' has a blank QueueName.
internal class T48BlankQueueName : IOptionsValidationTestCase
{
    public int TestCaseId => 48;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(options => options.ConnectionString = scope.ConnectionString);
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = string.Empty)
        );
    }
}
