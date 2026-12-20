using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then for topic 'order-events'.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced can't be registered for topic
// 'order-events' because it is already registered for queue 'orders'.
internal class T02TopicForMessageTypeWithQueue : IRegistrationRulesTestCase
{
    public int TestCaseId => 2;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddTopic<OrderPlaced>("order-events");
    }
}
