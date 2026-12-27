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

    public void EnsureQueuesAndTopicsHaveDifferentNames()
    {
        IReadOnlyList<ResolvedEntity> queues = ResolveEnabledQueues();
        IReadOnlyList<ResolvedEntity> topics = ResolveEnabledTopics();
        foreach (ResolvedEntity queue in queues)
        {
            ResolvedEntity? topic = topics.FirstOrDefault(topic => HaveSameName(queue, topic));
            if (topic is not null)
            {
                throw CreateCollisionException(queue, topic);
            }
        }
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
                    registration.LogicalEntityName,
                    _entityNameResolver.ResolveTopicName(options),
                    registration.GetNamespaceName()
                )
            );
        }

        return topics;
    }

    private static bool HaveSameName(ResolvedEntity queue, ResolvedEntity topic)
    {
        return queue.NamespaceName.EqualsOrdinal(topic.NamespaceName)
            && queue.EntityName.EqualsOrdinalIgnoreCase(topic.EntityName);
    }

    private static InvalidOperationException CreateCollisionException(ResolvedEntity queue, ResolvedEntity topic)
    {
        string namespaceDescription = queue.NamespaceName.EqualsOrdinal(NamespaceNames.Default)
            ? "the default namespace"
            : $"namespace '{queue.NamespaceName}'";

        return new InvalidOperationException(
            $"Queue '{queue.LogicalEntityName}' and topic '{topic.LogicalEntityName}' both use entity name "
            + $"'{queue.EntityName}' in {namespaceDescription}. A queue and a topic in one namespace can't have the "
            + "same entity name, so set a different QueueName or TopicName."
        );
    }

    private sealed record ResolvedEntity(string LogicalEntityName, string EntityName, string NamespaceName);
}
