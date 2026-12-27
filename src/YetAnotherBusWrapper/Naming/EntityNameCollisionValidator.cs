using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Naming;

internal sealed class EntityNameCollisionValidator
{
    private readonly EntityNameResolver _entityNameResolver;
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;

    public EntityNameCollisionValidator(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore,
        EntityNameResolver entityNameResolver
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
        _entityNameResolver = entityNameResolver;
    }

    public void EnsureEntityNamesAreUnique()
    {
        IReadOnlyList<ResolvedEntity> queues = ResolveEnabledQueues();
        IReadOnlyList<ResolvedEntity> topics = ResolveEnabledTopics();
        IReadOnlyList<ResolvedEntity> subscriptions = ResolveEnabledSubscriptions();
        EnsureQueuesAndTopicsHaveDifferentNames(queues, topics);
        EnsureQueuesHaveDifferentNames(queues);
        EnsureTopicsHaveDifferentNames(topics);
        EnsureSubscriptionsHaveDifferentNames(subscriptions);
    }

    private List<ResolvedEntity> ResolveEnabledQueues()
    {
        List<ResolvedEntity> queues = [];
        foreach (QueueRegistration registration in _registry.Queues)
        {
            QueueOptions options = _optionsStore.GetQueue(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            queues.Add(
                new ResolvedEntity(
                    EntityKind.Queue,
                    registration.LogicalEntityName,
                    _entityNameResolver.ResolveQueueName(options),
                    registration.GetNamespaceName()
                )
            );
        }

        return queues;
    }

    private List<ResolvedEntity> ResolveEnabledTopics()
    {
        List<ResolvedEntity> topics = [];
        foreach (TopicRegistration registration in _registry.Topics)
        {
            TopicOptions options = _optionsStore.GetTopic(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            topics.Add(
                new ResolvedEntity(
                    EntityKind.Topic,
                    registration.LogicalEntityName,
                    _entityNameResolver.ResolveTopicName(options),
                    registration.GetNamespaceName()
                )
            );
        }

        return topics;
    }

    private List<ResolvedEntity> ResolveEnabledSubscriptions()
    {
        List<ResolvedEntity> subscriptions = [];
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
            subscriptions.Add(
                new ResolvedEntity(
                    EntityKind.Subscription,
                    registration.LogicalEntityName,
                    $"{topicName}/{subscriptionName}",
                    registration.GetNamespaceName()
                )
            );
        }

        return subscriptions;
    }

    private static void EnsureQueuesAndTopicsHaveDifferentNames(
        IReadOnlyList<ResolvedEntity> queues,
        IReadOnlyList<ResolvedEntity> topics
    )
    {
        foreach (ResolvedEntity queue in queues)
        {
            ResolvedEntity? topic = topics.FirstOrDefault(topic => HaveSameName(queue, topic));
            if (topic is not null)
            {
                throw CreateCollisionException(
                    queue,
                    topic,
                    "A queue and a topic in one namespace can't have the same entity name, so set a different QueueName "
                    + "or TopicName."
                );
            }
        }
    }

    private static void EnsureQueuesHaveDifferentNames(IReadOnlyList<ResolvedEntity> queues)
    {
        EnsureNamesAreDifferent(
            queues,
            "Two queues in one namespace can't have the same entity name, so set a different QueueName."
        );
    }

    private static void EnsureTopicsHaveDifferentNames(IReadOnlyList<ResolvedEntity> topics)
    {
        EnsureNamesAreDifferent(
            topics,
            "Two topics in one namespace can't have the same entity name, so set a different TopicName."
        );
    }

    private static void EnsureSubscriptionsHaveDifferentNames(IReadOnlyList<ResolvedEntity> subscriptions)
    {
        EnsureNamesAreDifferent(
            subscriptions,
            "Two subscriptions of one topic can't have the same entity name, so set a different SubscriptionName."
        );
    }

    private static void EnsureNamesAreDifferent(IReadOnlyList<ResolvedEntity> entities, string resolution)
    {
        for (int index = 1; index < entities.Count; index++)
        {
            ResolvedEntity entity = entities[index];
            ResolvedEntity? earlierEntity = entities.Take(index).FirstOrDefault(other => HaveSameName(other, entity));
            if (earlierEntity is not null)
            {
                throw CreateCollisionException(earlierEntity, entity, resolution);
            }
        }
    }

    private static bool HaveSameName(ResolvedEntity first, ResolvedEntity second)
    {
        return first.NamespaceName.EqualsOrdinal(second.NamespaceName)
            && first.EntityName.EqualsOrdinalIgnoreCase(second.EntityName);
    }

    private static InvalidOperationException CreateCollisionException(
        ResolvedEntity first,
        ResolvedEntity second,
        string resolution
    )
    {
        string namespaceDescription = first.NamespaceName.EqualsOrdinal(NamespaceNames.Default)
            ? "the default namespace"
            : $"namespace '{first.NamespaceName}'";

        return new InvalidOperationException(
            $"{first.Kind} '{first.LogicalEntityName}' and {second.Kind.ToLogName()} '{second.LogicalEntityName}' both "
            + $"use entity name '{first.EntityName}' in {namespaceDescription}. {resolution}"
        );
    }

    private sealed record ResolvedEntity(
        EntityKind Kind,
        string LogicalEntityName,
        string EntityName,
        string NamespaceName
    );
}
