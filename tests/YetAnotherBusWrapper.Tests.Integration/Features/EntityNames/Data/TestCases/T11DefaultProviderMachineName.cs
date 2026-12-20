namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Uses the default instance name provider without WEBSITE_INSTANCE_ID and configures the queue name "orders" with
// UseInstanceSuffix on, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t011-orders-{MachineName}" with the lowercased machine name as the
// suffix, the order is delivered, and the queue is deleted on shutdown.
internal class T11DefaultProviderMachineName : IEntityNamesTestCase
{
    public int TestCaseId => 11;

    public string QueueName => "orders";

    public string InstanceName => string.Empty;

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Default;
}
