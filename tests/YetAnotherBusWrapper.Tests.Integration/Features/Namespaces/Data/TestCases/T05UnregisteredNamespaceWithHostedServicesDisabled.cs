using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers a queue and a topic that use namespace 'billing', which isn't registered, disables hosted services, and
// sends one order to each entity.
// Expect: the host starts, both SendAsync calls throw InvalidOperationException about the missing AddNamespace call,
// and the health checks of both entities are unhealthy with the same error.
internal class T05UnregisteredNamespaceWithHostedServicesDisabled : INamespacesTestCase
{
    public int TestCaseId => 5;

    public IReadOnlyList<string> ExistingQueues => [];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("invoices", new OrderPlaced("order-001", 1, OrderStatus.New), 0),
        new("invoice-events", new OrderPlaced("order-002", 2, OrderStatus.New), 0)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.DisableHostedServices();
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(
                    options => options.QueueName = context.Scope.GetQueueName("invoices")
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            "invoice-events",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options => options.TopicName = context.Scope.GetTopicName("invoice-events")
                );
            }
        );
    }

    public void ChangeSettingsAfterStart()
    {
    }
}
