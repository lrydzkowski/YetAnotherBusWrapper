using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then for topic 'orders'.
// Expect: Registration fails with InvalidOperationException saying topic 'orders' can't be registered for
// OrderPlaced because a queue with the same logical entity name is already registered for it.
internal class T20TopicWithNameOfQueue : IRegistrationRulesTestCase
{
    public int TestCaseId => 20;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddTopic<OrderPlaced>("orders");
    }
}
