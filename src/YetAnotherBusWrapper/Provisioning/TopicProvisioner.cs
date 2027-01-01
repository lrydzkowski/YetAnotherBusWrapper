using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class TopicProvisioner
{
    private readonly EntityClientProvider _clientProvider;
    private readonly EntityNameResolver _entityNameResolver;
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly ProvisioningRunner _runner;

    public TopicProvisioner(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore,
        EntityClientProvider clientProvider,
        EntityNameResolver entityNameResolver,
        ILogger<TopicProvisioner> logger
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
        _clientProvider = clientProvider;
        _entityNameResolver = entityNameResolver;
        _runner = new ProvisioningRunner(optionsStore, entityNameResolver, logger);
    }

    public Task CreateTopicsAsync(CancellationToken cancellationToken)
    {
        return _runner.CreateAsync(GetCandidates(), cancellationToken);
    }

    public Task DeleteTopicsAsync(CancellationToken cancellationToken)
    {
        return _runner.DeleteAsync(GetCandidates(), cancellationToken);
    }

    private IEnumerable<ProvisioningCandidate> GetCandidates()
    {
        foreach (TopicRegistration registration in _registry.Topics)
        {
            TopicOptions options = _optionsStore.GetTopic(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            yield return new ProvisioningCandidate(
                options.CreateOnStartup,
                options.FailStartupOnProvisioningError,
                options.DeleteOnShutdown,
                options.UseInstanceSuffix,
                registration.GetNamespaceName(),
                () => CreateEntity(registration, options)
            );
        }
    }

    private ProvisionedTopic CreateEntity(TopicRegistration registration, TopicOptions options)
    {
        return new ProvisionedTopic(
            registration,
            options,
            () => _clientProvider.GetTopicAdministrationClient(registration.LogicalEntityName),
            _entityNameResolver.ResolveTopicName(options)
        );
    }
}
