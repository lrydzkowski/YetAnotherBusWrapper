using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' twice.
// Expect: Registration fails with InvalidOperationException saying topic 'order-events' is already registered for
// OrderPlaced.
internal class T24SameTopicTwice : IRegistrationRulesTestCase
{
    public int TestCaseId => 24;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<OrderPlaced>("order-events");
    }
}
