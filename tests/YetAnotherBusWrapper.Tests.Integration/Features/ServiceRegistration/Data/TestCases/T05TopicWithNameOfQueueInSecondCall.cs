using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers OrderPlaced for queue 'orders' in the first AddYetAnotherBusWrapper call and for topic 'orders' in the
// second.
// Expect: the host isn't built and InvalidOperationException says topic 'orders' can't be registered because a queue
// with the same logical entity name is already registered for OrderPlaced.
internal class T05TopicWithNameOfQueueInSecondCall : IServiceRegistrationTestCase
{
    public int TestCaseId => 5;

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
        builder.AddTopic<OrderPlaced>(QueueLogicalName);
    }
}
