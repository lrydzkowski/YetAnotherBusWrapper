using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topics 'order-events' and 'order-events-copy' and subscription 'billing' twice on the
// second.
// Expect: Registration fails with InvalidOperationException saying subscription 'billing' is already registered for
// topic 'order-events-copy'.
internal class T27SameSubscriptionTwiceOnNamedTopic : IRegistrationRulesTestCase
{
    public int TestCaseId => 27;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<OrderPlaced>("order-events-copy");
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(
            "billing",
            topicLogicalEntityName: "order-events-copy"
        );
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(
            "billing",
            topicLogicalEntityName: "order-events-copy"
        );
    }
}
