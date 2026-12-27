using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' and then for topic 'order-events-copy'.
// Expect: Registration succeeds and the host is built without an exception.
internal class T04SecondTopicForMessageType : IRegistrationRulesTestCase
{
    public int TestCaseId => 4;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<OrderPlaced>("order-events-copy");
    }
}
