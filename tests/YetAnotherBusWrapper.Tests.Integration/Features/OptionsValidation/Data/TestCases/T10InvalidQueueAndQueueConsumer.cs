using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with MaxDeliveryCount 0 and a queue consumer with MaxConcurrentCalls 0.
// Expect: Host start fails with an AggregateException that contains both the queue and the queue consumer validation
// errors.
internal class T10InvalidQueueAndQueueConsumer : IOptionsValidationTestCase
{
    public int TestCaseId => 10;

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
