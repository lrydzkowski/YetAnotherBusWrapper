using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a 260 character queue name, 18 of which are the test prefix, with UseInstanceSuffix off, then sends and
// consumes one order.
// Expect: The queue is created with the configured name without a warning, the order is delivered, and the queue is
// deleted on shutdown.
internal class T04NameAtLimit : IEntityNamesTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "orders";

    public string QueueName => new('a', 242);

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
