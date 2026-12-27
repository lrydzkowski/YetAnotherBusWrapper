using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand. Turns the health checks of the queue and the billing
// subscription off and sets their MaxDeliveryCount to zero, which fails options validation.
// Expect: The overall status is Unhealthy. The queue and the billing subscription are still reported, as Unhealthy with
// the validation exception. The topic and the shipping subscription are Healthy.
internal class T20InvalidQueueAndSubscriptionOptions : IHealthChecksTestCase
{
    public int TestCaseId => 20;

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
        options.HealthCheckEnabled = false;
        options.MaxDeliveryCount = 0;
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

        options.HealthCheckEnabled = false;
        options.MaxDeliveryCount = 0;
    }
}
