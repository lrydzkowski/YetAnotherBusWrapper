using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid queue and a queue consumer with invalid MaxConcurrentCalls, PrefetchCount,
// MaxAutoLockRenewalDuration, MaxConcurrentSessions, and SessionIdleTimeout.
// Expect: Host start fails with one OptionsValidationException that lists all five invalid queue consumer values.
internal class T06QueueConsumerWithInvalidValues : IOptionsValidationTestCase
{
    public int TestCaseId => 6;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(
                        options =>
                        {
                            options.MaxConcurrentCalls = 0;
                            options.PrefetchCount = -1;
                            options.MaxAutoLockRenewalDuration = TimeSpan.FromSeconds(-1);
                            options.MaxConcurrentSessions = 0;
                            options.SessionIdleTimeout = TimeSpan.Zero;
                        }
                    );
            }
        );
    }
}
