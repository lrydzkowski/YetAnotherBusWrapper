using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers topic 'order-events' and two different consumers (BillingConsumer and ShippingConsumer) for the same
// subscription 'billing'.
// Expect: Registration fails with InvalidOperationException saying subscription 'billing' is already registered for
// topic 'order-events'.
internal class T09SameSubscriptionTwice : IRegistrationRulesTestCase
{
    public int TestCaseId => 9;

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
