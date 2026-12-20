namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a 300 character queue name with UseInstanceSuffix off, then sends and consumes one order.
// Expect: The queue name is cut to 260 characters with a warning, the queue is created with the cut name, the order is
// delivered, and the queue is deleted on shutdown.
internal class T04NameLongerThanLimit : IEntityNamesTestCase
{
    public int TestCaseId => 4;

    public string QueueName => new('a', 300);

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => false;
}
