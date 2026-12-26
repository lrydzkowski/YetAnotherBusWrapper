using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data.TestCases;

// Disables the queue (no queue name, empty connection string in its namespace) while the topic and both subscriptions
// stay enabled, then sends one report to the queue and one order to the topic.
// Expect: The host starts, the queue isn't provisioned and its consumer isn't started, the queue send throws
// InvalidOperationException "Can't send to queue 'reports' because it is disabled.", and the order is provisioned, sent
// and delivered to both billing and shipping.
internal class T01DisabledQueue : IDisabledEntitiesTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public ReportGenerated QueueMessage => new(1, "report-1");

    public OrderPlaced TopicMessage => new("order-001", 2, OrderStatus.New);

    public int ExpectedQueueDeliveries => 0;

    public int ExpectedBillingDeliveries => 1;

    public int ExpectedShippingDeliveries => 1;

    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
        options.ConnectionString = "";
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.Enabled = false;
        options.QueueName = null;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
    }
}
