using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then a queue consumer for queue 'missing'.
// Expect: Registration fails with InvalidOperationException saying queue 'missing' isn't registered and must be
// registered before its consumer.
internal class T16QueueConsumerWithUnknownName : IRegistrationRulesTestCase
{
    public int TestCaseId => 16;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("missing");
    }
}
