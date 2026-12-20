using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a queue consumer for OrderPlaced without registering a queue for it.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced has no registered queue and the queue
// must be registered before its consumer.
internal class T05QueueConsumerWithoutEntity : IRegistrationRulesTestCase
{
    public int TestCaseId => 5;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>();
    }
}
