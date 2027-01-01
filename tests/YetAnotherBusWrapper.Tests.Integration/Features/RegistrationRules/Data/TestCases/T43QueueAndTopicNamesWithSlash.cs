using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a queue and a topic with a subscription. The logical names of the queue and the topic contain slashes.
// Expect: Registration succeeds.
internal class T43QueueAndTopicNamesWithSlash : IRegistrationRulesTestCase
{
    public int TestCaseId => 43;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<ReportGenerated>("sales/reports");
        builder.AddTopic<OrderPlaced>(
            "sales/orders",
            topic => topic.AddSubscription<RecordingConsumer<OrderPlaced>>("billing")
        );
    }
}
