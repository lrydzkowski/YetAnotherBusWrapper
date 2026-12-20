namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.TestCases;

// Uses the default instance name provider with WEBSITE_INSTANCE_ID set to " Website-Instance-01 " and configures the
// queue name "orders" with UseInstanceSuffix on, then sends and consumes one order.
// Expect: The queue is created as "entity-names-t010-orders-website-instance-01" with the trimmed and lowercased
// WEBSITE_INSTANCE_ID as the suffix, the order is delivered, and the queue is deleted on shutdown.
internal class T10DefaultProviderWithWebsiteInstanceId : IEntityNamesTestCase
{
    public int TestCaseId => 10;

    public string QueueName => "orders";

    public string InstanceName => " Website-Instance-01 ";

    public bool UseInstanceSuffix => true;

    public InstanceNameProviderSource InstanceNameProviderSource => InstanceNameProviderSource.Default;
}
