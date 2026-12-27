using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders" with UseInstanceSuffix off, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t001-orders" without the instance suffix, the order is delivered, and
// the queue is deleted on shutdown.
internal class T01WithoutInstanceSuffix : IEntityNamesTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders";

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => false;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
