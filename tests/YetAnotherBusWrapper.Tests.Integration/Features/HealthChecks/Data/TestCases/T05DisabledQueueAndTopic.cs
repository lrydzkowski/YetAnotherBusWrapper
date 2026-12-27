using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Disables the queue and the topic, whose namespaces have empty connection strings, and runs the health checks without
// creating any entity.
// Expect: The overall status is Degraded and all four entries are Degraded, reporting the queue, the topic and both of
// its subscriptions as disabled.
internal class T05DisabledQueueAndTopic : IHealthChecksTestCase
{
    public int TestCaseId => 5;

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
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.Enabled = false;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
