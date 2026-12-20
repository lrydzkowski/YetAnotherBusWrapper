using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data.TestCases;

// Disables the queue (empty connection string, no queue name) while the topic and both subscriptions stay enabled, then
// sends one report to the queue and one order to the topic.
// Expect: The host starts, the queue isn't provisioned and its consumer isn't started, the queue send throws
// InvalidOperationException "Can't send to queue 'reports' because it is disabled.", and the order is provisioned, sent
// and delivered to both billing and shipping.
internal class T01DisabledQueue : IDisabledEntitiesTestCase
{
    public int TestCaseId => 1;

    public int ExpectedQueueDeliveries => 0;

    public int ExpectedBillingDeliveries => 1;

    public int ExpectedShippingDeliveries => 1;

    public void ConfigureQueue(QueueOptions options)
    {
        options.Enabled = false;
        options.ConnectionString = "";
        options.QueueName = null;
    }
}
