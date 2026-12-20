using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' and then for topic 'order-events-copy'.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced can't be registered for topic
// 'order-events-copy' because it is already registered for topic 'order-events'.
internal class T04SecondTopicForMessageType : IRegistrationRulesTestCase
{
    public int TestCaseId => 4;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<OrderPlaced>("order-events-copy");
    }
}
