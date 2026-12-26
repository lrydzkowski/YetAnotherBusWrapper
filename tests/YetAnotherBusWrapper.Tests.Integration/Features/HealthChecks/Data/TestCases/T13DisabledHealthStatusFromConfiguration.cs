using Microsoft.Extensions.Configuration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Disables the queue and the topic and sets DisabledHealthStatus of every entity by binding the options from
// configuration.
// Expect: The overall status is Unhealthy. All entries are reported as disabled. The queue and billing entries are
// Healthy, and the topic and shipping entries are Unhealthy.
internal class T13DisabledHealthStatusFromConfiguration : IHealthChecksTestCase
{
    private static readonly IConfiguration Configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Queue:Enabled"] = "false",
                ["Queue:DisabledHealthStatus"] = "Healthy",
                ["Topic:Enabled"] = "false",
                ["Topic:DisabledHealthStatus"] = "Unhealthy",
                ["Subscriptions:billing:DisabledHealthStatus"] = "Healthy",
                ["Subscriptions:shipping:DisabledHealthStatus"] = "Unhealthy"
            }
        )
        .Build();

    public int TestCaseId => 13;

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
        Configuration.GetSection("Queue").Bind(options);
    }

    public void ConfigureTopic(TopicOptions options)
    {
        Configuration.GetSection("Topic").Bind(options);
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        Configuration.GetSection($"Subscriptions:{subscriptionName}").Bind(options);
    }
}
