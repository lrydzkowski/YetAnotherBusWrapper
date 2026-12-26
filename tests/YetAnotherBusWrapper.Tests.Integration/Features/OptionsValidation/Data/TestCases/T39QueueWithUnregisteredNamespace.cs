using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace and a queue that uses namespace 'billing', which isn't registered.
// Expect: Host start fails with InvalidOperationException that names queue 'invoices', namespace 'billing', and the
// missing AddNamespace call.
internal class T39QueueWithUnregisteredNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 39;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(options => options.ConnectionString = scope.ConnectionString);
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("invoices"));
            }
        );
    }
}
