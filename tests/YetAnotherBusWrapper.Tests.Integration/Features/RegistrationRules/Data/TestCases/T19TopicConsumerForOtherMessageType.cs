using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for topic 'order-events', ReportGenerated for topic 'reports', and an OrderPlaced consumer for
// topic 'reports'.
// Expect: Registration fails with InvalidOperationException saying the consumer can't be registered for topic
// 'reports' because it is registered for ReportGenerated.
internal class T19TopicConsumerForOtherMessageType : IRegistrationRulesTestCase
{
    public int TestCaseId => 19;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events");
        builder.AddTopic<ReportGenerated>("reports");
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(
            "billing",
            topicLogicalEntityName: "reports"
        );
    }
}
