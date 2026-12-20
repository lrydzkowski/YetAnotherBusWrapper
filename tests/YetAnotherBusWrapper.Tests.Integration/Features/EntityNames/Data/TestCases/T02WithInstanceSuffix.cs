namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders" with UseInstanceSuffix on and instance name "instance-01", then sends and consumes
// one order.
// Expect: The queue is created as "entity-names-t002-orders-instance-01", the order is delivered, and the queue is
// deleted on shutdown.
internal class T02WithInstanceSuffix : IEntityNamesTestCase
{
    public int TestCaseId => 2;

    public string QueueName => "orders";

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => true;
}
