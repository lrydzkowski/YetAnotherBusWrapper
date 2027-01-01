using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with ClientRetry.TryTimeout set to one millisecond, and a queue with the largest
// possible MaxDeliveryCount that isn't created on startup.
// Expect: The host starts and stops without an exception, because MaxDeliveryCount has no upper limit and TryTimeout
// only has to be greater than zero.
internal class T63LargeMaxDeliveryCountAndShortTryTimeout : IOptionsValidationTestCase
{
    public int TestCaseId => 63;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.ClientRetry.TryTimeout = TimeSpan.FromMilliseconds(1);
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName("orders");
                    options.MaxDeliveryCount = int.MaxValue;
                }
            )
        );
    }
}
