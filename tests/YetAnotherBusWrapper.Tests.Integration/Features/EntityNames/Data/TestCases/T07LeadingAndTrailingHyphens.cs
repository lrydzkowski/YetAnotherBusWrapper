namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders--" and instance name "-_instance-01-" with UseInstanceSuffix on, then sends and
// consumes one order.
// Expect: Leading and trailing hyphens and unsupported characters are removed, so the queue is created as
// "entity-names-t007-orders-instance-01" with a warning about the changed queue name, the order is delivered, and the
// queue is deleted on shutdown.
internal class T07LeadingAndTrailingHyphens : IEntityNamesTestCase
{
    public int TestCaseId => 7;

    public string QueueName => "orders--";

    public string InstanceName => "-_instance-01-";

    public bool UseInstanceSuffix => true;
}
