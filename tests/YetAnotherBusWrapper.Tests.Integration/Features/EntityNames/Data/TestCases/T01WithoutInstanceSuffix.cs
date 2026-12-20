namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders" with UseInstanceSuffix off, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t001-orders" without the instance suffix, the order is delivered, and
// the queue is deleted on shutdown.
internal class T01WithoutInstanceSuffix : IEntityNamesTestCase
{
    public int TestCaseId => 1;

    public string QueueName => "orders";

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => false;
}
