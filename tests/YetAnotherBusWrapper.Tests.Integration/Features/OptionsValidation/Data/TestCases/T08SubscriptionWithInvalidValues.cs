using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid topic and a subscription with invalid MaxDeliveryCount, MaxConcurrentCalls, PrefetchCount,
// MaxAutoLockRenewalDuration, MaxConcurrentSessions, and SessionIdleTimeout.
// Expect: Host start fails with one OptionsValidationException that lists all six invalid values for subscription
// 'orders/billing'.
internal class T08SubscriptionWithInvalidValues : IOptionsValidationTestCase
{
    public int TestCaseId => 8;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "billing";
                            options.MaxDeliveryCount = 0;
                            options.MaxConcurrentCalls = 0;
                            options.PrefetchCount = -1;
                            options.MaxAutoLockRenewalDuration = TimeSpan.FromSeconds(-1);
                            options.MaxConcurrentSessions = 0;
                            options.SessionIdleTimeout = TimeSpan.FromSeconds(-1);
                        }
                    )
                );
            }
        );
    }
}
