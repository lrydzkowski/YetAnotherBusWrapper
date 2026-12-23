using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders', ReportGenerated for queue 'reports', and an OrderPlaced consumer for queue
// 'reports'.
// Expect: Registration fails with InvalidOperationException saying the consumer can't be registered for queue
// 'reports' because it is registered for ReportGenerated.
internal class T18QueueConsumerForOtherMessageType : IRegistrationRulesTestCase
{
    public int TestCaseId => 18;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<ReportGenerated>("reports");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("reports");
    }
}
