using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data;

public interface IHealthChecksTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string TopicLogicalName { get; }
    string TopicNamespaceName { get; }
    string BillingSubscriptionName { get; }
    string ShippingSubscriptionName { get; }
    IReadOnlyList<ExistingQueue> ExistingQueues { get; }
    IReadOnlyList<string> ExistingTopics { get; }
    IReadOnlyList<ExistingSubscription> ExistingSubscriptions { get; }
    bool RegistersBus { get; }

    void ConfigureBus(YetAnotherBusWrapperBuilder builder);

    void ConfigureQueueNamespace(NamespaceOptions options);

    void ConfigureTopicNamespace(NamespaceOptions options);

    void ConfigureQueue(QueueOptions options);

    void ConfigureTopic(TopicOptions options);

    void ConfigureSubscription(string subscriptionName, SubscriptionOptions options);
}
