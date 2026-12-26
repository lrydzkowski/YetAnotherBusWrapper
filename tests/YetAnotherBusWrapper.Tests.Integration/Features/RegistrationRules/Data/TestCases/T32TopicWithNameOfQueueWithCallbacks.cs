using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then for topic 'orders', both with callbacks.
// Expect: Registration fails with InvalidOperationException saying topic 'orders' can't be registered for
// OrderPlaced because a queue with the same logical entity name is already registered for it.
internal class T32TopicWithNameOfQueueWithCallbacks : IRegistrationRulesTestCase
{
    public int TestCaseId => 32;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders", queue => queue.AddConsumer<BillingConsumer>());
        builder.AddTopic<OrderPlaced>("orders", topic => topic.AddSubscription<BillingConsumer>("billing"));
    }
}
