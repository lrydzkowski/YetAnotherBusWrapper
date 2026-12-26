using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data;

public interface IDisabledEntitiesTestCase
{
    int TestCaseId { get; }
    string QueueLogicalName { get; }
    string TopicLogicalName { get; }
    string TopicNamespaceName { get; }
    string BillingSubscriptionName { get; }
    string ShippingSubscriptionName { get; }
    ReportGenerated QueueMessage { get; }
    OrderPlaced TopicMessage { get; }
    int ExpectedQueueDeliveries { get; }
    int ExpectedBillingDeliveries { get; }
    int ExpectedShippingDeliveries { get; }

    void ConfigureQueueNamespace(NamespaceOptions options);

    void ConfigureTopicNamespace(NamespaceOptions options);

    void ConfigureQueue(QueueOptions options);

    void ConfigureTopic(TopicOptions options);

    void ConfigureSubscription(string subscriptionName, SubscriptionOptions options);
}
