using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates all entities beforehand, disables only the billing subscription and runs the health checks.
// Expect: The overall status is Degraded, the billing entry is Degraded as disabled, and the queue, topic and shipping
// entries are Healthy.
internal class T06DisabledSubscription : IHealthChecksTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [new ExistingQueue("reports", RequiresSession: false)];

    public IReadOnlyList<string> ExistingTopics => ["orders"];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions =>
    [
        new ExistingSubscription("orders", "billing", RequiresSession: false),
        new ExistingSubscription("orders", "shipping", RequiresSession: false)
    ];

    public bool RegistersBus => true;

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
    }

    public void ConfigureTopic(TopicOptions options)
    {
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        if (subscriptionName != BillingSubscriptionName)
        {
            return;
        }

        options.Enabled = false;
    }
}
