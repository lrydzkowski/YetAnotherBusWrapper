using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events' and then a queue consumer for OrderPlaced.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced is registered for topic 'order-events',
// not a queue, and a topic consumer should be registered instead.
internal class T07QueueConsumerForTopic : IRegistrationRulesTestCase
{
    public int TestCaseId => 7;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>();
    }
}
