using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and shipping subscription beforehand, but not the billing subscription, and turns the health
// check of the billing subscription off.
// Expect: The overall status is Healthy. The queue, topic and shipping subscription report that they exist, and there is
// no entry for the billing subscription.
internal class T19DisabledSubscriptionHealthCheck : IHealthChecksTestCase
{
    public int TestCaseId => 19;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [new ExistingQueue("reports", RequiresSession: false)];

    public IReadOnlyList<string> ExistingTopics => ["orders"];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions =>
    [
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
        options.HealthCheckEnabled = subscriptionName != BillingSubscriptionName;
    }
}
