using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Configures the queue name "orders" with UseInstanceSuffix on and instance name "-_-", which has no letters or digits.
// Expect: Host start throws InvalidOperationException saying the instance name contains no letters or digits, the
// failed queue creation and deletion are logged as errors, no queue is created, and no order is delivered.
internal class T12InstanceNameWithoutLettersOrDigits : IEntityNamesTestCase
{
    public int TestCaseId => 12;

    public string QueueLogicalName => "orders";

    public string QueueName => "orders";

    public string InstanceName => "-_-";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Instance;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
