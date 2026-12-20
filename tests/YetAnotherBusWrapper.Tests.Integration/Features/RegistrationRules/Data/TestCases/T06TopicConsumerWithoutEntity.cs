using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a topic consumer for OrderPlaced with subscription 'billing' without registering a topic for it.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced has no registered topic and the topic
// must be registered before its consumer.
internal class T06TopicConsumerWithoutEntity : IRegistrationRulesTestCase
{
    public int TestCaseId => 6;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("billing");
    }
}
