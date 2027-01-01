using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand with names that contain uppercase letters, periods,
// underscores and, for the queue and the topic, slashes. Runs the health checks with the peek check kind.
// Expect: The overall status is Healthy, and each of the four entries has the entity name unchanged.
internal class T22NamesWithSeparatorsAndMixedCaseWithPeekCheck : IHealthChecksTestCase
{
    public int TestCaseId => 22;

    public string QueueLogicalName => "Sales/Reports.v2";

    public string TopicLogicalName => "Sales/Orders_v2";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "Billing.v2";

    public string ShippingSubscriptionName => "Shipping_EU";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [new("Sales/Reports.v2", false)];

    public IReadOnlyList<string> ExistingTopics => ["Sales/Orders_v2"];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions =>
    [
        new("Sales/Orders_v2", "Billing.v2", false),
        new("Sales/Orders_v2", "Shipping_EU", false)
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
