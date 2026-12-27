using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid queue and sets both shutdown timeouts to Timeout.InfiniteTimeSpan.
// Expect: The host starts and stops without an exception.
internal class T53InfiniteShutdownTimeouts : IOptionsValidationTestCase
{
    public int TestCaseId => 53;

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
                options.ConsumerStopTimeout = Timeout.InfiniteTimeSpan;
                options.EntityDeletionTimeout = Timeout.InfiniteTimeSpan;
            }
        );
    }
}
