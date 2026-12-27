using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers namespace 'billing' and a queue that doesn't choose a namespace, so it uses the default one, which isn't
// registered.
// Expect: Host start fails with InvalidOperationException that names queue 'orders' and the missing AddNamespace() call.
internal class T45QueueWithUnregisteredDefaultNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 45;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace("billing").Configure(options => options.ConnectionString = scope.ConnectionString);
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
            }
        );
    }
}
