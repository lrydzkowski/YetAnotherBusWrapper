using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures a 260 character queue name with UseInstanceSuffix on. After the 18 character test prefix, it has 226 "a"
// characters, the separators "-._/" and 12 "b" characters, so the cut lands right after the separators.
// Expect: The cut part drops all four trailing separators, the queue is created as the prefix and "a" characters
// followed by "-instance-01" with a warning, the order is delivered, and the queue is deleted on shutdown.
internal class T08CutEndingOnSeparators : IEntityNamesTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "orders";

    public string QueueName => $"{new string('a', 226)}-._/{new string('b', 12)}";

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
