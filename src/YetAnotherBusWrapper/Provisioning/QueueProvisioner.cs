using Microsoft.Extensions.Logging;
using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class QueueProvisioner
{
    private readonly EntityClientProvider _clientProvider;
    private readonly EntityNameResolver _entityNameResolver;
    private readonly EntityOptionsStore _optionsStore;
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly ProvisioningRunner _runner;

    public QueueProvisioner(
        YetAnotherBusWrapperRegistry registry,
        EntityOptionsStore optionsStore,
        EntityClientProvider clientProvider,
        EntityNameResolver entityNameResolver,
        ILogger<QueueProvisioner> logger
    )
    {
        _registry = registry;
        _optionsStore = optionsStore;
        _clientProvider = clientProvider;
        _entityNameResolver = entityNameResolver;
        _runner = new ProvisioningRunner(optionsStore, entityNameResolver, logger);
    }

    public Task CreateQueuesAsync(CancellationToken cancellationToken)
    {
        return _runner.CreateAsync(GetCandidates(), cancellationToken);
    }

    public Task DeleteQueuesAsync(CancellationToken cancellationToken)
    {
        return _runner.DeleteAsync(GetCandidates(), cancellationToken);
    }

    private IEnumerable<ProvisioningCandidate> GetCandidates()
    {
        foreach (QueueRegistration registration in _registry.Queues)
        {
            QueueOptions options = _optionsStore.GetQueue(registration.LogicalEntityName);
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

    private ProvisionedQueue CreateEntity(QueueRegistration registration, QueueOptions options)
    {
        return new ProvisionedQueue(
            registration,
            options,
            _optionsStore.GetQueueConsumer(registration.LogicalEntityName),
            () => _clientProvider.GetQueueAdministrationClient(registration.LogicalEntityName),
            _entityNameResolver.ResolveQueueName(options)
        );
    }
}
