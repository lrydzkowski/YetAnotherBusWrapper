using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand and turns the queue health check off. The administration
// connection string of the queue namespace points to a host that doesn't exist, so a queue check would fail.
// Expect: The overall status is Healthy. The topic and both subscriptions report that they exist, and there is no entry
// for the queue.
internal class T18DisabledQueueHealthCheck : IHealthChecksTestCase
{
    public int TestCaseId => 18;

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
        options.AdministrationConnectionString =
            "Endpoint=sb://health-checks.invalid;SharedAccessKeyName=listen;SharedAccessKey=key";
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.HealthCheckEnabled = false;
    }

    public void ConfigureTopic(TopicOptions options)
    {
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
