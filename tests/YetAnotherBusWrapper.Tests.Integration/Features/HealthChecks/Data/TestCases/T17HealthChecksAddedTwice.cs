using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Creates the queue, topic and both subscriptions beforehand and calls AddHealthChecks().AddYetAnotherBusWrapper()
// twice on the same service collection.
// Expect: The report has one Healthy entry for each of the four entities, and no duplicate check name error is thrown.
internal class T17HealthChecksAddedTwice : IHealthChecksTestCase
{
    public int TestCaseId => 17;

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
        builder.Services.AddHealthChecks().AddYetAnotherBusWrapper();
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
