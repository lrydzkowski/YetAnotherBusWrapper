using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers topic 'order-events' with subscription 'billing' twice in its callback, for two different consumers.
// Expect: Registration fails with InvalidOperationException saying subscription 'billing' is already registered for
// topic 'order-events'.
internal class T31SameSubscriptionTwiceInTopicCallback : IRegistrationRulesTestCase
{
    public int TestCaseId => 31;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.AddSubscription<BillingConsumer>("billing");
                topic.AddSubscription<ShippingConsumer>("billing");
            }
        );
    }
}
