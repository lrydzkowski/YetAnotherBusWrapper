using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class EntityOptionsStore
{
    private readonly IOptionsFactory<NamespaceOptions> _namespaceOptionsFactory;
    private readonly ConcurrentDictionary<string, NamespaceOptions> _namespaces = new(StringComparer.Ordinal);
    private readonly IOptionsFactory<QueueConsumerOptions> _queueConsumerOptionsFactory;
    private readonly ConcurrentDictionary<string, QueueConsumerOptions> _queueConsumers = new(StringComparer.Ordinal);
    private readonly IOptionsFactory<QueueOptions> _queueOptionsFactory;
    private readonly ConcurrentDictionary<string, QueueOptions> _queues = new(StringComparer.Ordinal);
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly IOptionsFactory<SubscriptionOptions> _subscriptionOptionsFactory;
    private readonly ConcurrentDictionary<string, SubscriptionOptions> _subscriptions = new(StringComparer.Ordinal);
    private readonly IOptionsFactory<TopicOptions> _topicOptionsFactory;
    private readonly ConcurrentDictionary<string, TopicOptions> _topics = new(StringComparer.Ordinal);

    public EntityOptionsStore(
        YetAnotherBusWrapperRegistry registry,
        IOptionsFactory<NamespaceOptions> namespaceOptionsFactory,
        IOptionsFactory<QueueOptions> queueOptionsFactory,
        IOptionsFactory<QueueConsumerOptions> queueConsumerOptionsFactory,
        IOptionsFactory<TopicOptions> topicOptionsFactory,
        IOptionsFactory<SubscriptionOptions> subscriptionOptionsFactory
    )
    {
        _registry = registry;
        _namespaceOptionsFactory = namespaceOptionsFactory;
        _queueOptionsFactory = queueOptionsFactory;
        _queueConsumerOptionsFactory = queueConsumerOptionsFactory;
        _topicOptionsFactory = topicOptionsFactory;
        _subscriptionOptionsFactory = subscriptionOptionsFactory;
    }

    public NamespaceOptions GetNamespace(string namespaceName)
    {
        return _namespaces.GetOrAdd(namespaceName, _namespaceOptionsFactory.Create);
    }

    public QueueOptions GetQueue(string logicalEntityName)
    {
        return _queues.GetOrAdd(logicalEntityName, CreateQueueOptions);
    }

    public QueueConsumerOptions GetQueueConsumer(string logicalEntityName)
    {
        return _queueConsumers.GetOrAdd(logicalEntityName, _queueConsumerOptionsFactory.Create);
    }

    public TopicOptions GetTopic(string logicalEntityName)
    {
        return _topics.GetOrAdd(logicalEntityName, CreateTopicOptions);
    }

    public SubscriptionOptions GetSubscription(string logicalEntityName)
    {
        return _subscriptions.GetOrAdd(logicalEntityName, CreateSubscriptionOptions);
    }

    private QueueOptions CreateQueueOptions(string logicalEntityName)
    {
        QueueOptions options = _queueOptionsFactory.Create(logicalEntityName);
        options.QueueName ??= logicalEntityName;

        return options;
    }

    private TopicOptions CreateTopicOptions(string logicalEntityName)
    {
        TopicOptions options = _topicOptionsFactory.Create(logicalEntityName);
        options.TopicName ??= logicalEntityName;

        return options;
    }

    private SubscriptionOptions CreateSubscriptionOptions(string logicalEntityName)
    {
        SubscriptionOptions options = _subscriptionOptionsFactory.Create(logicalEntityName);
        options.SubscriptionName ??= _registry.FindSubscription(logicalEntityName)?.SubscriptionLogicalName;

        return options;
    }
}
