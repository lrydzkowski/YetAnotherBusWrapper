using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class EntityOptionsStore
{
    private readonly IOptionsMonitor<NamespaceOptions> _namespaceOptions;
    private readonly IOptionsMonitor<QueueConsumerOptions> _queueConsumerOptions;
    private readonly IOptionsMonitor<QueueOptions> _queueOptions;
    private readonly IOptionsMonitor<SubscriptionOptions> _subscriptionOptions;
    private readonly IOptionsMonitor<TopicOptions> _topicOptions;

    public EntityOptionsStore(
        IOptionsMonitor<NamespaceOptions> namespaceOptions,
        IOptionsMonitor<QueueOptions> queueOptions,
        IOptionsMonitor<QueueConsumerOptions> queueConsumerOptions,
        IOptionsMonitor<TopicOptions> topicOptions,
        IOptionsMonitor<SubscriptionOptions> subscriptionOptions
    )
    {
        _namespaceOptions = namespaceOptions;
        _queueOptions = queueOptions;
        _queueConsumerOptions = queueConsumerOptions;
        _topicOptions = topicOptions;
        _subscriptionOptions = subscriptionOptions;
    }

    public NamespaceOptions GetNamespace(string namespaceName)
    {
        return _namespaceOptions.Get(namespaceName);
    }

    public QueueOptions GetQueue(string logicalEntityName)
    {
        return _queueOptions.Get(logicalEntityName);
    }

    public QueueConsumerOptions GetQueueConsumer(string logicalEntityName)
    {
        return _queueConsumerOptions.Get(logicalEntityName);
    }

    public TopicOptions GetTopic(string logicalEntityName)
    {
        return _topicOptions.Get(logicalEntityName);
    }

    public SubscriptionOptions GetSubscription(string logicalEntityName)
    {
        return _subscriptionOptions.Get(logicalEntityName);
    }
}
