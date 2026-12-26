using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class UsedNamespaceValidator
{
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;

    public UsedNamespaceValidator(YetAnotherBusWrapperRegistry registry, EntityOptionsStore optionsStore)
    {
        _registry = registry;
        _optionsStore = optionsStore;
    }

    public void EnsureUsedNamespacesAreValid()
    {
        foreach (QueueRegistration registration in _registry.Queues)
        {
            if (_optionsStore.GetQueue(registration.LogicalEntityName).Enabled)
            {
                EnsureNamespaceIsValid(EntityKind.Queue, registration);
            }
        }

        foreach (TopicRegistration registration in _registry.Topics)
        {
            if (_optionsStore.GetTopic(registration.LogicalEntityName).Enabled)
            {
                EnsureNamespaceIsValid(EntityKind.Topic, registration);
            }
        }
    }

    public void EnsureNamespaceIsRegistered(EntityKind kind, IEntityRegistration registration)
    {
        string namespaceName = registration.GetNamespaceName();
        if (_registry.IsNamespaceRegistered(namespaceName))
        {
            return;
        }

        string problem = namespaceName.EqualsOrdinal(NamespaceNames.Default)
            ? "the default namespace, which isn't registered. Call AddNamespace() to register it."
            : $"namespace '{namespaceName}', which isn't registered. Call AddNamespace(\"{namespaceName}\") to "
            + "register it.";

        throw new InvalidOperationException($"{kind} '{registration.LogicalEntityName}' uses {problem}");
    }

    private void EnsureNamespaceIsValid(EntityKind kind, IEntityRegistration registration)
    {
        EnsureNamespaceIsRegistered(kind, registration);
        _optionsStore.GetNamespace(registration.GetNamespaceName());
    }
}
