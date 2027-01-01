using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class SubscriptionProvisioner
{
    private readonly EntityClientProvider _clientProvider;
    private readonly EntityNameResolver _entityNameResolver;
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly ProvisioningRunner _runner;

    public SubscriptionProvisioner(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore,
        EntityClientProvider clientProvider,
        EntityNameResolver entityNameResolver,
        ILogger<SubscriptionProvisioner> logger
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
        _clientProvider = clientProvider;
        _entityNameResolver = entityNameResolver;
        _runner = new ProvisioningRunner(optionsStore, entityNameResolver, logger);
    }

    public Task CreateSubscriptionsAsync(CancellationToken cancellationToken)
    {
        return _runner.CreateAsync(GetCandidates(), cancellationToken);
    }

    public Task DeleteSubscriptionsAsync(CancellationToken cancellationToken)
    {
        return _runner.DeleteAsync(GetCandidates(), cancellationToken);
    }

    private IEnumerable<ProvisioningCandidate> GetCandidates()
    {
        foreach (SubscriptionRegistration registration in _registry.Subscriptions)
        {
            TopicOptions topicOptions = _optionsStore.GetTopic(registration.TopicLogicalEntityName);
            SubscriptionOptions options = _optionsStore.GetSubscription(registration.LogicalEntityName);
            if (!topicOptions.Enabled || !options.Enabled)
            {
                continue;
            }

            yield return new ProvisioningCandidate(
                options.CreateOnStartup,
                options.FailStartupOnProvisioningError,
                options.DeleteOnShutdown,
                options.UseInstanceSuffix,
                registration.GetNamespaceName(),
                () => CreateEntity(registration, topicOptions, options)
            );
        }
    }

    private ProvisionedSubscription CreateEntity(
        SubscriptionRegistration registration,
        TopicOptions topicOptions,
        SubscriptionOptions options
    )
    {
        return new ProvisionedSubscription(
            registration,
            options,
            () => _clientProvider.GetTopicAdministrationClient(registration.TopicLogicalEntityName),
            _entityNameResolver.ResolveTopicName(topicOptions),
            _entityNameResolver.ResolveSubscriptionName(options)
        );
    }
}
