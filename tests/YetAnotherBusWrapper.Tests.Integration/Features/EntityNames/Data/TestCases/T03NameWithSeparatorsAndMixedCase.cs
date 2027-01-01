using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "Orders_v1.new/eu" and instance name "Instance_02.West" with UseInstanceSuffix on, then
// sends and consumes one order.
// Expect: The configured name is used unchanged and only the instance suffix is sanitized, so the queue is created as
// "entity-names-t003-Orders_v1.new/eu-instance02west" without a warning, the order is delivered, and the queue is
// deleted on shutdown. The emulator lists queue names in lowercase.
internal class T03NameWithSeparatorsAndMixedCase : IEntityNamesTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public string QueueName => "Orders_v1.new/eu";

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
