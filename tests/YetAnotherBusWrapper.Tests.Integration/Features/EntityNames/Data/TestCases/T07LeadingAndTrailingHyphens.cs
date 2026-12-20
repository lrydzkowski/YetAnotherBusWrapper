using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders--" and instance name "-_instance-01-" with UseInstanceSuffix on, then sends and
// consumes one order.
// Expect: Leading and trailing hyphens and unsupported characters are removed, so the queue is created as
// "entity-names-t007-orders-instance-01" with a warning about the changed queue name, the order is delivered, and the
// queue is deleted on shutdown.
internal class T07LeadingAndTrailingHyphens : IEntityNamesTestCase
{
    public int TestCaseId => 7;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders--";

    public string InstanceName => "-_instance-01-";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
