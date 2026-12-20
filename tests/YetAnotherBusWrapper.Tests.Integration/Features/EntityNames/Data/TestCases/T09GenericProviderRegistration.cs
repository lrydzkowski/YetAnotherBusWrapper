namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Registers FixedInstanceNameProvider with UseInstanceNameProvider<TProvider>() and configures the queue name "orders"
// with UseInstanceSuffix on, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t009-orders-fixed-instance-01" with the suffix from
// FixedInstanceNameProvider, the order is delivered, and the queue is deleted on shutdown.
internal class T09GenericProviderRegistration : IEntityNamesTestCase
{
    public int TestCaseId => 9;

    public string QueueName => "orders";

    public string InstanceName => FixedInstanceNameProvider.InstanceName;

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Generic;
}
