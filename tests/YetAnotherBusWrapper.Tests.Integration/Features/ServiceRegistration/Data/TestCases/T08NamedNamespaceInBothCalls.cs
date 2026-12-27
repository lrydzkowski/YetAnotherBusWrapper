using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers namespace 'billing' in both AddYetAnotherBusWrapper calls.
// Expect: the host isn't built and InvalidOperationException says namespace 'billing' is already registered.
internal class T08NamedNamespaceInBothCalls : IServiceRegistrationTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "order-events";

    public bool QueueExistsBeforeStart => false;

    public IReadOnlyList<OrderPlaced> Orders => [];

    public IReadOnlyList<ReportGenerated> Reports => [];

    public void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddNamespace("billing");
    }

    public void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddNamespace("billing");
    }
}
