using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Connections;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class SharedClientOptionsValidator
{
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;

    public SharedClientOptionsValidator(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
    }

    public void EnsureConsistentClientOptions()
    {
        Dictionary<ServiceBusConnection, ClientUsage> firstUsages = [];
        Dictionary<ServiceBusConnection, ClientUsage> firstAdministrationUsages = [];
        foreach (ClientUsage usage in GetEnabledClientUsages())
        {
            if (!firstUsages.TryAdd(usage.Connections.Main, usage))
            {
                ClientUsage firstUsage = firstUsages[usage.Connections.Main];
                string sharedClientRule = DescribeSharedClientRule(usage.Connections.Main);
                EnsureSameRetryOptions(firstUsage, usage, sharedClientRule);
                EnsureSameTransportType(firstUsage, usage, sharedClientRule);
            }

            if (!firstAdministrationUsages.TryAdd(usage.Connections.Administration, usage))
            {
                EnsureSameRetryOptions(
                    firstAdministrationUsages[usage.Connections.Administration],
                    usage,
                    DescribeSharedAdministrationClientRule(usage.Connections.Administration)
                );
            }
        }
    }

    private IEnumerable<ClientUsage> GetEnabledClientUsages()
    {
        foreach (QueueRegistration registration in _registry.Queues)
        {
            QueueOptions options = _optionsStore.GetQueue(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            yield return ClientUsage.From(
                EntityKind.Queue,
                registration.LogicalEntityName,
                EntityConnectionResolver.Resolve(options),
                options.ClientRetry,
                options.TransportType
            );
        }

        foreach (TopicRegistration registration in _registry.Topics)
        {
            TopicOptions options = _optionsStore.GetTopic(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            yield return ClientUsage.From(
                EntityKind.Topic,
                registration.LogicalEntityName,
                EntityConnectionResolver.Resolve(options),
                options.ClientRetry,
                options.TransportType
            );
        }
    }

    private static string DescribeSharedClientRule(ServiceBusConnection connection)
    {
        return $"which use the same {connection.Description}. Registrations that share a "
            + $"{connection.Description} share one client";
    }

    private static string DescribeSharedAdministrationClientRule(ServiceBusConnection connection)
    {
        return $"which use the same administration {connection.Description}. Registrations that share an "
            + $"administration {connection.Description} share one administration client";
    }

    private static void EnsureSameRetryOptions(ClientUsage first, ClientUsage other, string sharedClientRule)
    {
        if (first.RetrySettings == other.RetrySettings)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Client retry options differ between {first.Entity} and {other.Entity}, {sharedClientRule}, so their "
            + "client retry options must match."
        );
    }

    private static void EnsureSameTransportType(ClientUsage first, ClientUsage other, string sharedClientRule)
    {
        if (first.TransportType == other.TransportType)
        {
            return;
        }

        throw new InvalidOperationException(
            $"Transport types differ between {first.Entity} and {other.Entity}, {sharedClientRule}, so their "
            + "transport types must match."
        );
    }

    private sealed record ClientUsage(
        string Entity,
        EntityConnections Connections,
        RetrySettings RetrySettings,
        ServiceBusTransportType TransportType
    )
    {
        public static ClientUsage From(
            EntityKind kind,
            string logicalEntityName,
            EntityConnections connections,
            ClientRetryOptions retryOptions,
            ServiceBusTransportType transportType
        )
        {
            return new ClientUsage(
                $"{kind.ToLogName()} '{logicalEntityName}'",
                connections,
                new RetrySettings(retryOptions.MaxRetries, retryOptions.TryTimeout, retryOptions.MaxDelay),
                transportType
            );
        }
    }

    private sealed record RetrySettings(int MaxRetries, TimeSpan TryTimeout, TimeSpan MaxDelay);
}
