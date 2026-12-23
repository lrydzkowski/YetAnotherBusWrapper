using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queues 'orders' and 'orders-copy' and then a queue consumer without naming its queue.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced is registered for several queues,
// listing both, and that 'queueLogicalEntityName' chooses one.
internal class T14QueueConsumerWithSeveralQueues : IRegistrationRulesTestCase
{
    public int TestCaseId => 14;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<OrderPlaced>("orders-copy");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>();
    }
}
