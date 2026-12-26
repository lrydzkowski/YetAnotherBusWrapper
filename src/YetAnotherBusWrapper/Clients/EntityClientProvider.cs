using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Clients;

internal sealed class EntityClientProvider
{
    private readonly NamespaceClientProvider _namespaceClientProvider;
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly UsedNamespaceValidator _usedNamespaceValidator;

    public EntityClientProvider(
        YetAnotherBusWrapperRegistry registry,
        UsedNamespaceValidator usedNamespaceValidator,
        NamespaceClientProvider namespaceClientProvider
    )
    {
        _registry = registry;
        _usedNamespaceValidator = usedNamespaceValidator;
        _namespaceClientProvider = namespaceClientProvider;
    }

    public ServiceBusClient GetQueueClient(string logicalEntityName)
    {
        return _namespaceClientProvider.GetClient(GetQueueNamespaceName(logicalEntityName));
    }

    public ServiceBusAdministrationClient GetQueueAdministrationClient(string logicalEntityName)
    {
        return _namespaceClientProvider.GetAdministrationClient(GetQueueNamespaceName(logicalEntityName));
    }

    public ServiceBusClient GetTopicClient(string logicalEntityName)
    {
        return _namespaceClientProvider.GetClient(GetTopicNamespaceName(logicalEntityName));
    }

    public ServiceBusAdministrationClient GetTopicAdministrationClient(string logicalEntityName)
    {
        return _namespaceClientProvider.GetAdministrationClient(GetTopicNamespaceName(logicalEntityName));
    }

    private string GetQueueNamespaceName(string logicalEntityName)
    {
        return GetRegisteredNamespaceName(EntityKind.Queue, _registry.GetQueue(logicalEntityName));
    }

    private string GetTopicNamespaceName(string logicalEntityName)
    {
        return GetRegisteredNamespaceName(EntityKind.Topic, _registry.GetTopic(logicalEntityName));
    }

    private string GetRegisteredNamespaceName(EntityKind kind, IEntityRegistration registration)
    {
        _usedNamespaceValidator.EnsureNamespaceIsRegistered(kind, registration);

        return registration.GetNamespaceName();
    }
}
