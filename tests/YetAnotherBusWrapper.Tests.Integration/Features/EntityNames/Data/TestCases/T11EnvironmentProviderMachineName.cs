using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Registers EnvironmentInstanceNameProvider without WEBSITE_INSTANCE_ID and configures the queue name "orders" with
// UseInstanceSuffix on, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t011-orders-{MachineName}" with the lowercased machine name as the
// suffix, the order is delivered, and the queue is deleted on shutdown.
internal class T11EnvironmentProviderMachineName : IEntityNamesTestCase
{
    public int TestCaseId => 11;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders";

    public string InstanceName => string.Empty;

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Environment;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
