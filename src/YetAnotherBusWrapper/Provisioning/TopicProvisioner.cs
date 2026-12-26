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
    private readonly ProvisioningSettingsResolver _settingsResolver;

    public TopicProvisioner(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore,
        EntityClientProvider clientProvider,
        EntityNameResolver entityNameResolver,
        ProvisioningSettingsResolver settingsResolver,
        ILogger<TopicProvisioner> logger
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
        _clientProvider = clientProvider;
        _entityNameResolver = entityNameResolver;
        _settingsResolver = settingsResolver;
        _runner = new ProvisioningRunner(logger);
    }

    public async Task CreateTopicsAsync(CancellationToken cancellationToken)
    {
        foreach (TopicRegistration registration in _registry.Topics)
        {
            TopicOptions options = _optionsStore.GetTopic(registration.LogicalEntityName);
            if (!options.Enabled)
            {
                continue;
            }

            ProvisioningSettings settings = _settingsResolver.Resolve(registration, options);
            if (!settings.CreateOnStartup)
            {
                continue;
            }

            await _runner.CreateAsync(
                CreateEntity(registration, options),
                settings.FailStartupOnProvisioningError,
                cancellationToken
            );
        }
    }

    public async Task DeleteTopicsAsync(CancellationToken cancellationToken)
    {
        foreach (TopicRegistration registration in _registry.Topics)
        {
            TopicOptions options = _optionsStore.GetTopic(registration.LogicalEntityName);
            if (!options.Enabled || !options.DeleteOnShutdown)
            {
                continue;
            }

            await _runner.DeleteAsync(CreateEntity(registration, options), cancellationToken);
        }
    }

    private ProvisionedTopic CreateEntity(TopicRegistration registration, TopicOptions options)
    {
        return new ProvisionedTopic(
            registration,
            options,
            _clientProvider.GetTopicAdministrationClient(registration.LogicalEntityName),
            _entityNameResolver
        );
    }
}
