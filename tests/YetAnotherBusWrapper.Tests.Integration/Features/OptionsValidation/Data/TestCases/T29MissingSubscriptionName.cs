using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid topic and a subscription whose SubscriptionName is null. Both are created on startup.
// Expect: Host starts, and subscription 'orders/billing' is created as 'billing'.
internal class T29MissingSubscriptionName : IOptionsValidationTestCase
{
    public int TestCaseId => 29;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = null;
                            options.CreateOnStartup = true;
                        }
                    )
                );
            }
        );
    }
}
