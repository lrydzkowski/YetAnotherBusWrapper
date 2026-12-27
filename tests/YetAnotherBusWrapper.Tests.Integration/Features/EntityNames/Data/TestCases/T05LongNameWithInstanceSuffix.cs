using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a 300 character queue name with UseInstanceSuffix on and instance name "instance-01", then sends and
// consumes one order.
// Expect: The base name is cut so the full name with the "-instance-01" suffix fits in 260 characters, a warning is
// logged, the order is delivered, and the queue is deleted on shutdown.
internal class T05LongNameWithInstanceSuffix : IEntityNamesTestCase
{
    public int TestCaseId => 5;

    public string QueueLogicalName => "orders";

    public string QueueName => new('a', 300);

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
