using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.HealthChecks;

internal sealed class EntityHealthCheckRegistrations : IConfigureOptions<HealthCheckServiceOptions>
{
    private const string NamePrefix = "yetanotherbuswrapper";

    private readonly IServiceProvider _serviceProvider;

    public EntityHealthCheckRegistrations(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void Configure(HealthCheckServiceOptions options)
    {
        YetAnotherBusWrapperRegistry registry = _serviceProvider.GetService<YetAnotherBusWrapperRegistry>()
            ?? throw new InvalidOperationException(
                "YetAnotherBusWrapper health checks require AddYetAnotherBusWrapper to be called on the service collection."
            );

        EntityOptionsStore optionsStore = _serviceProvider.GetRequiredService<EntityOptionsStore>();
        AddQueues(options, registry, optionsStore);
        AddTopics(options, registry, optionsStore);
        AddSubscriptions(options, registry, optionsStore);
    }

    private static void AddQueues(
        HealthCheckServiceOptions options,
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore
    )
    {
        foreach (QueueRegistration queue in registry.Queues)
        {
            AddRegistration(
                options,
                EntityKind.Queue,
                queue.LogicalEntityName,
                () => optionsStore.GetQueue(queue.LogicalEntityName).HealthCheckEnabled,
                (checker, cancellationToken) => checker.CheckQueueAsync(queue.LogicalEntityName, cancellationToken)
            );
        }
    }

    private static void AddTopics(
        HealthCheckServiceOptions options,
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore
    )
    {
        foreach (TopicRegistration topic in registry.Topics)
        {
            AddRegistration(
                options,
                EntityKind.Topic,
                topic.LogicalEntityName,
                () => optionsStore.GetTopic(topic.LogicalEntityName).HealthCheckEnabled,
                (checker, cancellationToken) => checker.CheckTopicAsync(topic.LogicalEntityName, cancellationToken)
            );
        }
    }

    private static void AddSubscriptions(
        HealthCheckServiceOptions options,
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore
    )
    {
        foreach (SubscriptionRegistration subscription in registry.Subscriptions)
        {
            AddRegistration(
                options,
                EntityKind.Subscription,
                subscription.LogicalEntityName,
                () => optionsStore.GetSubscription(subscription.LogicalEntityName).HealthCheckEnabled,
                (checker, cancellationToken) => checker.CheckSubscriptionAsync(subscription, cancellationToken)
            );
        }
    }

    private static void AddRegistration(
        HealthCheckServiceOptions options,
        EntityKind kind,
        string logicalEntityName,
        Func<bool> getHealthCheckEnabled,
        Func<EntityHealthChecker, CancellationToken, Task<HealthCheckResult>> check
    )
    {
        if (!IsHealthCheckEnabled(getHealthCheckEnabled))
        {
            return;
        }

        options.Registrations.Add(CreateRegistration(kind, logicalEntityName, check));
    }

    private static bool IsHealthCheckEnabled(Func<bool> getHealthCheckEnabled)
    {
        try
        {
            return getHealthCheckEnabled();
        }
        catch (OptionsValidationException)
        {
            return true;
        }
    }

    private static HealthCheckRegistration CreateRegistration(
        EntityKind kind,
        string logicalEntityName,
        Func<EntityHealthChecker, CancellationToken, Task<HealthCheckResult>> check
    )
    {
        return new HealthCheckRegistration(
            $"{NamePrefix}-{kind.ToLogName()}-{logicalEntityName}",
            serviceProvider => new EntityHealthCheck(
                cancellationToken => check(serviceProvider.GetRequiredService<EntityHealthChecker>(), cancellationToken)
            ),
            null,
            null
        );
    }
}
