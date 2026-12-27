using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Naming;

internal sealed partial class StartupEntityLogger
{
    private readonly EntityNameResolver _entityNameResolver;
    private readonly ILogger<StartupEntityLogger> _logger;
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;

    public StartupEntityLogger(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore,
        EntityNameResolver entityNameResolver,
        ILogger<StartupEntityLogger> logger
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
        _entityNameResolver = entityNameResolver;
        _logger = logger;
    }

    public void ResolveAndLogEnabledEntities()
    {
        LogEnabledQueues();
        LogEnabledTopics();
        LogEnabledSubscriptions();
    }

    private void LogEnabledQueues()
    {
        foreach (QueueRegistration registration in _registry.Queues)
        {
            QueueOptions options = _optionsStore.GetQueue(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            LogEntity(
                EntityKind.Queue,
                registration.LogicalEntityName,
                _entityNameResolver.ResolveQueueName(options),
                registration.GetNamespaceName()
            );
        }
    }

    private void LogEnabledTopics()
    {
        foreach (TopicRegistration registration in _registry.Topics)
        {
            TopicOptions options = _optionsStore.GetTopic(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            LogEntity(
                EntityKind.Topic,
                registration.LogicalEntityName,
                _entityNameResolver.ResolveTopicName(options),
                registration.GetNamespaceName()
            );
        }
    }

    private void LogEnabledSubscriptions()
    {
        foreach (SubscriptionRegistration registration in _registry.Subscriptions)
        {
            TopicOptions topicOptions = _optionsStore.GetTopic(registration.TopicLogicalEntityName);
            SubscriptionOptions options = _optionsStore.GetSubscription(registration.LogicalEntityName);
            if (!topicOptions.Enabled || !options.Enabled)
            {
                continue;
            }

            string topicName = _entityNameResolver.ResolveTopicName(topicOptions);
            string subscriptionName = _entityNameResolver.ResolveSubscriptionName(options);
            LogEntity(
                EntityKind.Subscription,
                registration.LogicalEntityName,
                $"{topicName}/{subscriptionName}",
                registration.GetNamespaceName()
            );
        }
    }

    private void LogEntity(EntityKind kind, string logicalEntityName, string entityName, string namespaceName)
    {
        if (namespaceName.EqualsOrdinal(NamespaceNames.Default))
        {
            LogEntityInDefaultNamespace(kind, logicalEntityName, entityName);

            return;
        }

        LogEntityInNamespace(kind, logicalEntityName, entityName, namespaceName);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "{EntityKind} '{LogicalEntityName}' (entity name '{EntityName}') uses the default namespace"
    )]
    private partial void LogEntityInDefaultNamespace(
        EntityKind entityKind,
        string logicalEntityName,
        string entityName
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "{EntityKind} '{LogicalEntityName}' (entity name '{EntityName}') uses namespace '{NamespaceName}'"
    )]
    private partial void LogEntityInNamespace(
        EntityKind entityKind,
        string logicalEntityName,
        string entityName,
        string namespaceName
    );
}
