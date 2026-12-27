using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Registers FixedInstanceNameProvider with UseInstanceNameProvider<TProvider>() and configures the queue name "orders"
// with UseInstanceSuffix on, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t009-orders-fixed-instance-01" with the suffix from
// FixedInstanceNameProvider, the order is delivered, and the queue is deleted on shutdown.
internal class T09GenericProviderRegistration : IEntityNamesTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders";

    public string InstanceName => FixedInstanceNameProvider.InstanceName;

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Generic;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
