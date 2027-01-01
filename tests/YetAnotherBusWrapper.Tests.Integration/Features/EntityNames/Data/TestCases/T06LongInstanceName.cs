using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a 258 character queue name, 18 of which are the test prefix, with UseInstanceSuffix on and a 64 character
// instance name, then sends and consumes one order.
// Expect: The instance suffix is replaced by a 16 character hash ("f5cde3a810be9604") and the configured part is cut so
// the name fits in 260 characters, a warning is logged, the order is delivered, and the queue is deleted on shutdown.
internal class T06LongInstanceName : IEntityNamesTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "orders";

    public string QueueName => new('a', 240);

    public string InstanceName => "9f2c4e6a8b0d1f3e5a7c9b1d3f5e7a9c0b2d4f6e8a1c3e5b7d9f0a2c4e6b8d1f";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
