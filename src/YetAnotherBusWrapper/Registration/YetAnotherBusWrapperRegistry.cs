using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Registration;

internal sealed class YetAnotherBusWrapperRegistry
{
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

    public string GetQueueLogicalEntityName(Type messageType, string? queueLogicalEntityName)
    {
        if (queueLogicalEntityName is null)
        {
            return FindSingleEntityName(
                EntityKind.Queue,
                _queues,
                EntityKind.Topic,
                _topics,
                messageType,
                nameof(queueLogicalEntityName)
            );
        }

        EnsureEntityHasMessageType(EntityKind.Queue, _queues, messageType, queueLogicalEntityName);

        return queueLogicalEntityName;
    }

    public string GetTopicLogicalEntityName(Type messageType, string? topicLogicalEntityName)
    {
        if (topicLogicalEntityName is null)
        {
            return FindSingleEntityName(
                EntityKind.Topic,
                _topics,
                EntityKind.Queue,
                _queues,
                messageType,
                nameof(topicLogicalEntityName)
            );
        }

        EnsureEntityHasMessageType(EntityKind.Topic, _topics, messageType, topicLogicalEntityName);

        return topicLogicalEntityName;
    }

    private static string FindSingleEntityName(
        EntityKind kind,
        IReadOnlyCollection<IEntityRegistration> registrations,
        EntityKind otherKind,
        IReadOnlyCollection<IEntityRegistration> otherRegistrations,
        Type messageType,
        string nameParameter
    )
    {
        IReadOnlyList<string> names = GetLogicalEntityNames(registrations, messageType);
        if (names.Count == 1)
        {
            return names[0];
        }

        if (names.Count > 1)
        {
            throw new InvalidOperationException(
                $"Message type '{messageType.FullName}' is registered for several {kind.ToLogName()}s: "
                + $"{FormatNames(names)}. Pass '{nameParameter}' to choose the {kind.ToLogName()} of the consumer."
            );
        }

        throw CreateNoEntityException(
            kind,
            otherKind,
            GetLogicalEntityNames(otherRegistrations, messageType),
            messageType
        );
    }

    private static InvalidOperationException CreateNoEntityException(
        EntityKind kind,
        EntityKind otherKind,
        IReadOnlyList<string> otherNames,
        Type messageType
    )
    {
        string kindName = kind.ToLogName();
        if (otherNames.Count > 0)
        {
            string otherKindName = otherKind.ToLogName();
            string plural = otherNames.Count > 1 ? "s" : string.Empty;

            return new InvalidOperationException(
                $"Message type '{messageType.FullName}' is registered for {otherKindName}{plural} "
                + $"{FormatNames(otherNames)}, not a {kindName}. Register a {otherKindName} consumer instead."
            );
        }

        return new InvalidOperationException(
            $"Message type '{messageType.FullName}' has no registered {kindName}. Register the {kindName} before its "
            + "consumer."
        );
    }

    private static void EnsureEntityHasMessageType(
        EntityKind kind,
        IReadOnlyCollection<IEntityRegistration> registrations,
        Type messageType,
        string logicalEntityName
    )
    {
        IEntityRegistration? registration = FindByName(registrations, logicalEntityName);
        if (registration is null)
        {
            throw new InvalidOperationException(
                $"{kind} '{logicalEntityName}' isn't registered. Register the {kind.ToLogName()} before its consumer."
            );
        }

        if (registration.MessageType != messageType)
        {
            throw new InvalidOperationException(
                $"A consumer of message type '{messageType.FullName}' can't be registered for {kind.ToLogName()} "
                + $"'{logicalEntityName}' because it is registered for message type "
                + $"'{registration.MessageType.FullName}'."
            );
        }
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

    private static IEntityRegistration? FindByName(
        IReadOnlyCollection<IEntityRegistration> registrations,
        string logicalEntityName
    )
    {
        return registrations.FirstOrDefault(registration =>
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
