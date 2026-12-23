using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topics 'order-events' and 'order-events-copy' and then a topic consumer without naming its
// topic.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced is registered for several topics,
// listing both, and that 'topicLogicalEntityName' chooses one.
internal class T15TopicConsumerWithSeveralTopics : IRegistrationRulesTestCase
{
    public int TestCaseId => 15;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<OrderPlaced>("order-events-copy");
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("billing");
    }
}
