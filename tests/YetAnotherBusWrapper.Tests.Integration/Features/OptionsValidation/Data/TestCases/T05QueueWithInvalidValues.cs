using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with out-of-range ClientRetry values, and a queue with MaxDeliveryCount 0 and a 19
// second DuplicateDetectionWindow that uses it.
// Expect: Host start fails with an AggregateException that lists the three invalid namespace values and the two invalid
// queue values.
internal class T05QueueWithInvalidValues : IOptionsValidationTestCase
{
    public int TestCaseId => 5;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.ClientRetry = new ClientRetryOptions
                    {
                        MaxRetries = -1,
                        TryTimeout = TimeSpan.FromMinutes(61),
                        MaxDelay = TimeSpan.FromSeconds(-1)
                    };
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName("orders");
                    options.MaxDeliveryCount = 0;
                    options.DuplicateDetectionWindow = TimeSpan.FromSeconds(19);
                }
            )
        );
    }
}
