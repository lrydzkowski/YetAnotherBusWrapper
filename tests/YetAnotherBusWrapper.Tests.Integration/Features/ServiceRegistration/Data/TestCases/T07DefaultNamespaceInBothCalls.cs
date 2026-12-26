using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers the default namespace in both AddYetAnotherBusWrapper calls.
// Expect: the host isn't built and InvalidOperationException says the default namespace is already registered.
internal class T07DefaultNamespaceInBothCalls : IServiceRegistrationTestCase
{
    public int TestCaseId => 7;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "order-events";

    public bool QueueExistsBeforeStart => false;

    public IReadOnlyList<OrderPlaced> Orders => [];

    public IReadOnlyList<ReportGenerated> Reports => [];

    public void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddNamespace();
    }

    public void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddNamespace();
    }
}
