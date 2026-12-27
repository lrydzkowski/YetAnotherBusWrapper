using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Registers only AddHealthChecks().AddYetAnotherBusWrapper() without calling AddYetAnotherBusWrapper on the service
// collection, then runs the health checks.
// Expect: Resolving the health check service throws InvalidOperationException saying the health checks require
// AddYetAnotherBusWrapper, and no entries are reported.
internal class T08HealthChecksWithoutBusRegistration : IHealthChecksTestCase
{
    public int TestCaseId => 8;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public IReadOnlyList<string> ExistingTopics => [];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public bool RegistersBus => false;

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
    }
}
