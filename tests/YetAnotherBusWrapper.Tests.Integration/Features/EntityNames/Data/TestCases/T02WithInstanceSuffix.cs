using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders" with UseInstanceSuffix on and instance name "instance-01", then sends and consumes
// one order.
// Expect: The queue is created as "entity-names-t002-orders-instance-01", the order is delivered, and the queue is
// deleted on shutdown.
internal class T02WithInstanceSuffix : IEntityNamesTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders";

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
