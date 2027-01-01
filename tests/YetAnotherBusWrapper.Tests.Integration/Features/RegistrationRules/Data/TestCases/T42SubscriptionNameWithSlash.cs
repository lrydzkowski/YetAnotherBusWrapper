using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a subscription whose logical name contains a slash and sets a valid SubscriptionName.
// Expect: Registration fails with ArgumentException about the 'subscriptionLogicalName' parameter that names the
// subscription and the topic and says that a slash isn't allowed.
internal class T42SubscriptionNameWithSlash : IRegistrationRulesTestCase
{
    public int TestCaseId => 42;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic => topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                "billing/eu",
                subscription => subscription.Options.Configure(options => options.SubscriptionName = "billing-eu")
            )
        );
    }
}
