using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a queue name of 229 "a" characters, a hyphen and 50 "b" characters with UseInstanceSuffix on, so the cut
// lands on the hyphen.
// Expect: The cut base name drops the trailing hyphen, the queue is created as the prefix and "a" characters followed
// by "-instance-01" with a warning, the order is delivered, and the queue is deleted on shutdown.
internal class T08CutEndingOnHyphen : IEntityNamesTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "orders";

    public string QueueName => $"{new string('a', 229)}-{new string('b', 50)}";

    public string InstanceName => "instance-01";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
