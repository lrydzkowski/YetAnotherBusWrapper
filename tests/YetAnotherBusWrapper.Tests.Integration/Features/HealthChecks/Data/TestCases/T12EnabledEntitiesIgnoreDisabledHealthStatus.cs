using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Keeps all entities enabled and creates only the topic and the billing subscription. DisabledHealthStatus is Unhealthy
// on the existing entities and Healthy on the missing queue and shipping subscription.
// Expect: The overall status is Unhealthy. The topic and billing entries are Healthy, and the queue and shipping
// entries are Unhealthy as missing.
internal class T12EnabledEntitiesIgnoreDisabledHealthStatus : IHealthChecksTestCase
{
    public int TestCaseId => 12;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public IReadOnlyList<string> ExistingTopics => ["orders"];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions =>
    [
        new ExistingSubscription("orders", "billing", RequiresSession: false)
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
        options.DisabledHealthStatus = HealthStatus.Healthy;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.DisabledHealthStatus = HealthStatus.Unhealthy;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.DisabledHealthStatus = subscriptionName == BillingSubscriptionName
            ? HealthStatus.Unhealthy
            : HealthStatus.Healthy;
    }
}
