using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without connection settings, and a queue with MaxDeliveryCount 0 that uses it.
// Expect: Host start fails with an AggregateException that contains the errors of the default namespace and queue
// 'orders'.
internal class T46InvalidQueueInInvalidNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 46;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.MaxDeliveryCount = 0;
                    }
                );
            }
        );
    }
}
