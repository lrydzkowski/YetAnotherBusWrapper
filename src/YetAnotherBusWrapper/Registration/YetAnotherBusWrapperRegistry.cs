using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Registration;

internal sealed class YetAnotherBusWrapperRegistry
{
    private readonly HashSet<string> _namespaces = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Type> _queueConsumers = new(StringComparer.Ordinal);
    private readonly List<QueueRegistration> _queues = [];
    private readonly Dictionary<string, SubscriptionRegistration> _subscriptions = new(StringComparer.Ordinal);
    private readonly List<TopicRegistration> _topics = [];

    public IReadOnlyCollection<QueueRegistration> Queues => _queues;

    public IReadOnlyCollection<TopicRegistration> Topics => _topics;

    public IReadOnlyCollection<SubscriptionRegistration> Subscriptions => _subscriptions.Values;

    public bool HostedServicesDisabled { get; private set; }

    public void DisableHostedServices()
    {
        HostedServicesDisabled = true;
    }

    public void AddNamespace(string name)
    {
        if (!_namespaces.Add(name))
        {
            throw new InvalidOperationException(
                name.EqualsOrdinal(NamespaceNames.Default)
                    ? "The default namespace is already registered."
                    : $"Namespace '{name}' is already registered."
            );
        }
    }

    public bool IsNamespaceRegistered(string name)
    {
        return _namespaces.Contains(name);
    }

    public void AddQueue(QueueRegistration registration)
    {
        EnsureNameIsNotRegistered(EntityKind.Queue, _queues, registration);
        EnsureSenderKeyIsNotUsed(EntityKind.Queue, registration, EntityKind.Topic, _topics);
        _queues.Add(registration);
    }

    public void AddTopic(TopicRegistration registration)
    {
        EnsureNameIsNotRegistered(EntityKind.Topic, _topics, registration);
        EnsureSenderKeyIsNotUsed(EntityKind.Topic, registration, EntityKind.Queue, _queues);
        _topics.Add(registration);
    }

    public void AddQueueConsumer(string queueLogicalEntityName, Type consumerType)
    {
        if (!_queueConsumers.TryAdd(queueLogicalEntityName, consumerType))
        {
            throw new InvalidOperationException(
                $"Consumer '{consumerType.FullName}' can't be registered for queue '{queueLogicalEntityName}' because "
                + $"consumer '{_queueConsumers[queueLogicalEntityName].FullName}' is already registered for it."
            );
        }
    }

    public void AddSubscription(SubscriptionRegistration registration)
    {
        if (!_subscriptions.TryAdd(registration.LogicalEntityName, registration))
        {
            throw new InvalidOperationException(
                $"Subscription '{registration.SubscriptionLogicalName}' is already registered for topic "
                + $"'{registration.TopicLogicalEntityName}'."
            );
        }
    }

    public QueueRegistration GetQueue(string logicalEntityName)
    {
        return FindByName(_queues, logicalEntityName)
            ?? throw new InvalidOperationException($"Queue '{logicalEntityName}' isn't registered.");
    }

    public TopicRegistration GetTopic(string logicalEntityName)
    {
        return FindByName(_topics, logicalEntityName)
            ?? throw new InvalidOperationException($"Topic '{logicalEntityName}' isn't registered.");
    }

    public SubscriptionRegistration GetSubscription(string logicalEntityName)
    {
        return FindSubscription(logicalEntityName)
            ?? throw new InvalidOperationException($"Subscription '{logicalEntityName}' isn't registered.");
    }

    public SubscriptionRegistration? FindSubscription(string logicalEntityName)
    {
        return _subscriptions.GetValueOrDefault(logicalEntityName);
    }

    public IReadOnlyList<string> GetSenderKeys(Type messageType)
    {
        return [.. GetLogicalEntityNames(_queues, messageType), .. GetLogicalEntityNames(_topics, messageType)];
    }

    public string GetSingleSenderKey(Type messageType)
    {
        IReadOnlyList<string> senderKeys = GetSenderKeys(messageType);
        if (senderKeys.Count == 1)
        {
            return senderKeys[0];
        }

        throw new InvalidOperationException(
            $"Message type '{messageType.FullName}' has several queues or topics, so its sender can't be resolved "
            + $"without a key. Resolve it as a keyed service with one of these keys: {FormatNames(senderKeys)}."
        );
    }

    private static void EnsureNameIsNotRegistered(
        EntityKind kind,
        IReadOnlyCollection<IEntityRegistration> registrations,
        IEntityRegistration newRegistration
    )
    {
        IEntityRegistration? existingRegistration = FindByName(registrations, newRegistration.LogicalEntityName);
        if (existingRegistration is null)
        {
            return;
        }

        if (existingRegistration.MessageType == newRegistration.MessageType)
        {
            throw new InvalidOperationException(
                $"{kind} '{newRegistration.LogicalEntityName}' is already registered for message type "
                + $"'{newRegistration.MessageType.FullName}'."
            );
        }

        throw new InvalidOperationException(
            $"{kind} '{newRegistration.LogicalEntityName}' can't be registered for message type "
            + $"'{newRegistration.MessageType.FullName}' because it is already registered for message type "
            + $"'{existingRegistration.MessageType.FullName}'."
        );
    }

    private static void EnsureSenderKeyIsNotUsed(
        EntityKind kind,
        IEntityRegistration newRegistration,
        EntityKind otherKind,
        IReadOnlyCollection<IEntityRegistration> otherRegistrations
    )
    {
        IEntityRegistration? otherRegistration = FindByName(otherRegistrations, newRegistration.LogicalEntityName);
        if (otherRegistration?.MessageType != newRegistration.MessageType)
        {
            return;
        }

        throw new InvalidOperationException(
            $"{kind} '{newRegistration.LogicalEntityName}' can't be registered for message type "
            + $"'{newRegistration.MessageType.FullName}' because a {otherKind.ToLogName()} with the same logical "
            + "entity name is already registered for it. The name is the key of the sender, so use different names."
        );
    }

    private static TRegistration? FindByName<TRegistration>(
        IReadOnlyCollection<TRegistration> registrations,
        string logicalEntityName
    )
        where TRegistration : class, IEntityRegistration
    {
        return registrations.FirstOrDefault(
            registration =>
                registration.LogicalEntityName.EqualsOrdinal(logicalEntityName)
        );
    }

    private static IReadOnlyList<string> GetLogicalEntityNames(
        IReadOnlyCollection<IEntityRegistration> registrations,
        Type messageType
    )
    {
        return registrations.Where(registration => registration.MessageType == messageType)
            .Select(registration => registration.LogicalEntityName)
            .ToList();
    }

    private static string FormatNames(IReadOnlyList<string> names)
    {
        return string.Join(", ", names.Select(name => $"'{name}'"));
    }
}
