using Microsoft.Extensions.Diagnostics.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Disables the queue and the topic, with DisabledHealthStatus Healthy on the queue and Unhealthy on the topic. The
// billing subscription sets Healthy and the shipping subscription keeps the default.
// Expect: The overall status is Unhealthy. All entries are reported as disabled. The queue is Healthy and the topic is
// Unhealthy. The billing entry is Healthy and the shipping entry is Degraded, because a subscription doesn't use the
// setting of its topic.
internal class T10DisabledHealthStatus : IHealthChecksTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public IReadOnlyList<string> ExistingTopics => [];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public bool RegistersBus => true;

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
        options.ConnectionString = "";
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
        options.ConnectionString = "";
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.Enabled = false;
        options.DisabledHealthStatus = HealthStatus.Healthy;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.Enabled = false;
        options.DisabledHealthStatus = HealthStatus.Unhealthy;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        if (subscriptionName != BillingSubscriptionName)
        {
            return;
        }

        options.DisabledHealthStatus = HealthStatus.Healthy;
    }
}
