using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' twice with callbacks, each with subscription 'billing'.
// Expect: Registration fails with InvalidOperationException saying topic 'order-events' is already registered for
// OrderPlaced.
internal class T30SameTopicTwiceWithCallbacks : IRegistrationRulesTestCase
{
    public int TestCaseId => 30;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events", topic => topic.AddSubscription<BillingConsumer>("billing"));
        builder.AddTopic<OrderPlaced>("order-events", topic => topic.AddSubscription<BillingConsumer>("billing"));
    }
}
