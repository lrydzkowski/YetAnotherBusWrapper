using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid queue and sets ConsumerStopTimeout to zero and EntityDeletionTimeout to two days.
// Expect: Host start fails with one OptionsValidationException that lists both invalid shutdown timeouts.
internal class T52InvalidShutdownTimeouts : IOptionsValidationTestCase
{
    public int TestCaseId => 52;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
        builder.Shutdown.Configure(
            options =>
            {
                options.ConsumerStopTimeout = TimeSpan.Zero;
                options.EntityDeletionTimeout = TimeSpan.FromDays(2);
            }
        );
    }
}
