using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers queue 'orders' in a callback with MaxDeliveryCount 0 and a consumer with MaxConcurrentCalls 0.
// Expect: Host start fails with an AggregateException that contains the validation errors of queue 'orders' and queue
// consumer 'orders'.
internal class T32InvalidQueueAndConsumerInCallback : IOptionsValidationTestCase
{
    public int TestCaseId => 32;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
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
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(options => options.MaxConcurrentCalls = 0);
            }
        );
    }
}
