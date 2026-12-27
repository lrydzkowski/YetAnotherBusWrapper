using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'orders' and then for queue 'orders'.
// Expect: Registration fails with InvalidOperationException saying queue 'orders' can't be registered for
// OrderPlaced because a topic with the same logical entity name is already registered for it.
internal class T21QueueWithNameOfTopic : IRegistrationRulesTestCase
{
    public int TestCaseId => 21;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("orders");
        builder.AddQueue<OrderPlaced>("orders");
    }
}
