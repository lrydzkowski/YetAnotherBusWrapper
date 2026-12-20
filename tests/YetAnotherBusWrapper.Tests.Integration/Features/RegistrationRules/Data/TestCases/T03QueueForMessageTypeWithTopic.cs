using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' and then for queue 'orders'.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced can't be registered for queue 'orders'
// because it is already registered for topic 'order-events'.
internal class T03QueueForMessageTypeWithTopic : IRegistrationRulesTestCase
{
    public int TestCaseId => 3;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddQueue<OrderPlaced>("orders");
    }
}
