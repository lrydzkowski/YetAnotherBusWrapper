using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders_v1.new/eu" and instance name "Instance_02.West" with UseInstanceSuffix on, then
// sends and consumes one order.
// Expect: Unsupported characters are removed and the name is lowercased, so the queue is created as
// "entity-names-t003-ordersv1neweu-instance02west" with a warning about the changed queue name, the order is delivered,
// and the queue is deleted on shutdown.
internal class T03InvalidCharacters : IEntityNamesTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders_v1.new/eu";

    public string InstanceName => "Instance_02.West";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
