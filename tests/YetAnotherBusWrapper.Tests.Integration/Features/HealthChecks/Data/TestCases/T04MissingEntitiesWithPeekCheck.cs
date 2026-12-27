using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Runs the health checks with the Peek check kind on the queue and subscriptions when no entity exists.
// Expect: The overall status is Unhealthy, the queue and subscription entries fail with ServiceBusException
// (MessagingEntityNotFound), and the topic entry reports that the topic doesn't exist.
internal class T04MissingEntitiesWithPeekCheck : IHealthChecksTestCase
{
    public int TestCaseId => 4;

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
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }

    public void ConfigureTopic(TopicOptions options)
    {
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.HealthCheck = HealthCheckKind.Peek;
    }
}
