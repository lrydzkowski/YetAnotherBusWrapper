using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' and then a topic consumer for topic 'missing'.
// Expect: Registration fails with InvalidOperationException saying topic 'missing' isn't registered and must be
// registered before its consumer.
internal class T17TopicConsumerWithUnknownName : IRegistrationRulesTestCase
{
    public int TestCaseId => 17;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(
            "billing",
            topicLogicalEntityName: "missing"
        );
    }
}
