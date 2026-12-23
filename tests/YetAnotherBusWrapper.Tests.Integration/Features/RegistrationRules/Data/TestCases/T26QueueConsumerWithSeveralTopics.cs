using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topics 'order-events' and 'order-events-copy' and then a queue consumer.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced is registered for both topics, not a
// queue, and a topic consumer should be registered instead.
internal class T26QueueConsumerWithSeveralTopics : IRegistrationRulesTestCase
{
    public int TestCaseId => 26;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<OrderPlaced>("order-events-copy");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>();
    }
}
