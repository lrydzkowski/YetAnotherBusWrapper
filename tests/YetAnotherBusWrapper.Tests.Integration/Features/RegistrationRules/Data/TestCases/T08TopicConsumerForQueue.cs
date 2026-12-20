using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then a topic consumer for OrderPlaced with subscription 'billing'.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced is registered for queue 'orders', not a
// topic, and a queue consumer should be registered instead.
internal class T08TopicConsumerForQueue : IRegistrationRulesTestCase
{
    public int TestCaseId => 8;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("billing");
    }
}
