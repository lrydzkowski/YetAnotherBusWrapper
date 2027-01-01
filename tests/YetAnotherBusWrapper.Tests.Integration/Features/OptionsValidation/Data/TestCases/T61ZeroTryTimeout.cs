using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with ClientRetry.TryTimeout set to zero, and a queue that uses it.
// Expect: Host start fails with an OptionsValidationException saying that ClientRetry.TryTimeout of the default
// namespace must be greater than zero and at most one hour.
internal class T61ZeroTryTimeout : IOptionsValidationTestCase
{
    public int TestCaseId => 61;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.ClientRetry.TryTimeout = TimeSpan.Zero;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
