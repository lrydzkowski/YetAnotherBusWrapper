using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers valid topic 'orders' in a callback with subscription 'billing' that has MaxConcurrentCalls 0.
// Expect: Host start fails with an OptionsValidationException that names subscription 'orders/billing'.
internal class T33InvalidSubscriptionInCallback : IOptionsValidationTestCase
{
    public int TestCaseId => 33;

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
                            options.MaxConcurrentCalls = 0;
                        }
                    )
                );
            }
        );
    }
}
