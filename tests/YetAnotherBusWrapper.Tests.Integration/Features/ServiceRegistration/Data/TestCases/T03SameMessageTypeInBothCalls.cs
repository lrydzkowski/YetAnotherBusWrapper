using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers OrderPlaced for queue 'orders' in the first AddYetAnotherBusWrapper call and for queue 'orders-copy' in the
// second call.
// Expect: the host isn't built and InvalidOperationException says OrderPlaced can't be registered for queue
// 'orders-copy' because it is already registered for queue 'orders'.
internal class T03SameMessageTypeInBothCalls : IServiceRegistrationTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "reports";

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
    }
}
