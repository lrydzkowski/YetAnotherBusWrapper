using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers OrderPlaced for queue 'orders' in both AddYetAnotherBusWrapper calls.
// Expect: the host isn't built and InvalidOperationException says queue 'orders' is already registered for OrderPlaced.
internal class T04SameQueueInBothCalls : IServiceRegistrationTestCase
{
    public int TestCaseId => 4;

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
        builder.AddQueue<OrderPlaced>(QueueLogicalName);
    }
}
