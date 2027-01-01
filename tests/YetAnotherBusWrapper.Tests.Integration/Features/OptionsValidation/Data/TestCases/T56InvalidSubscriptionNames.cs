using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with five subscriptions whose SubscriptionName contains a slash, has 51 characters, starts with an
// underscore, ends with a hyphen, or both starts with a period and contains a letter outside ASCII.
// Expect: Host start fails with an OptionsValidationException for each subscription that names SubscriptionName and the
// broken rule. The last subscription breaks two rules and both are listed.
internal class T56InvalidSubscriptionNames : IOptionsValidationTestCase
{
    public int TestCaseId => 56;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "slash",
                    subscription => subscription.Options.Configure(
                        options => options.SubscriptionName = "orders/billing"
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "too-long",
                    subscription => subscription.Options.Configure(
                        options => options.SubscriptionName = new string('a', 51)
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "first-character",
                    subscription => subscription.Options.Configure(
                        options => options.SubscriptionName = "_orders"
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "last-character",
                    subscription => subscription.Options.Configure(
                        options => options.SubscriptionName = "orders-"
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "two-rules",
                    subscription => subscription.Options.Configure(
                        options => options.SubscriptionName = ".zamówienia"
                    )
                );
            }
        );
    }
}
