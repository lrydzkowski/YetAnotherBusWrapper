using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers a queue and a topic that use the default namespace, which isn't registered, disables hosted services, and
// sends one order to each entity.
// Expect: the host starts, both SendAsync calls throw InvalidOperationException about the missing AddNamespace() call,
// and the health checks of both entities are unhealthy with the same error.
internal class T08UnregisteredDefaultNamespaceWithHostedServicesDisabled : INamespacesTestCase
{
    public int TestCaseId => 8;

    public IReadOnlyList<string> ExistingQueues => [];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New), 0),
        new("order-events", new OrderPlaced("order-002", 2, OrderStatus.New), 0)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.DisableHostedServices();
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddTopic<OrderPlaced>("order-events");
    }

    public void ChangeSettingsAfterStart()
    {
    }
}
