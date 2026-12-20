namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a 300 character queue name with UseInstanceSuffix on and instance name "instance-01", then sends and
// consumes one order.
// Expect: The base name is cut so the full name with the "-instance-01" suffix fits in 260 characters, a warning is
// logged, the order is delivered, and the queue is deleted on shutdown.
internal class T05LongNameWithInstanceSuffix : IEntityNamesTestCase
{
    public int TestCaseId => 5;

    public string QueueName => new('a', 300);

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => true;
}
