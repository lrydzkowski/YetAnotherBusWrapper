using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand, turns the topic health check off, and uses the Peek check
// kind on the queue and subscriptions. The administration connection string of the topic namespace points to a host that
// doesn't exist, so any check that needs manage rights on that namespace would fail.
// Expect: The overall status is Healthy. The queue and both subscriptions report that they exist, and there is no entry
// for the topic.
internal class T15DisabledTopicHealthCheck : IHealthChecksTestCase
{
    public int TestCaseId => 15;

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
        options.AdministrationConnectionString =
            "Endpoint=sb://health-checks.invalid;SharedAccessKeyName=listen;SharedAccessKey=key";
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.HealthCheckEnabled = false;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }
}
