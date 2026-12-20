using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a disabled queue with invalid values and a queue consumer with MaxConcurrentCalls 0.
// Expect: Host starts without errors because the disabled queue and its consumer skip validation, and the consumer is
// logged as not started because the entity is disabled.
internal class T09DisabledQueueWithInvalidValues : IOptionsValidationTestCase
{
    public int TestCaseId => 9;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.Enabled = false;
                    options.MaxDeliveryCount = 0;
                    options.DuplicateDetectionWindow = TimeSpan.FromSeconds(-1);
                    options.ClientRetry.MaxRetries = -1;
                }
            );
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>()
            .Configure(options => options.MaxConcurrentCalls = 0);
    }
}
