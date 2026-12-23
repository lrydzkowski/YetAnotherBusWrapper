using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers OrderPlaced for queue 'orders' in the first AddYetAnotherBusWrapper call, and for queue 'orders-copy' with
// an unnamed queue consumer in the second.
// Expect: the host isn't built and InvalidOperationException says OrderPlaced is registered for several queues.
internal class T06AmbiguousConsumerInSecondCall : IServiceRegistrationTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "order-events";

    public bool QueueExistsBeforeStart => false;

    public IReadOnlyList<OrderPlaced> Orders => [];

    public IReadOnlyList<ReportGenerated> Reports => [];

    public void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddQueue<OrderPlaced>(QueueLogicalName);
    }

    public void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddQueue<OrderPlaced>("orders-copy");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>();
    }
}
