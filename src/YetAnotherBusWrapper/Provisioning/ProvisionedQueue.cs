using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class ProvisionedQueue : IProvisionedEntity
{
    private readonly QueueConsumerOptions _consumerOptions;
    private readonly Func<ServiceBusAdministrationClient> _getClient;
    private readonly QueueOptions _options;
    private readonly QueueRegistration _registration;

    public ProvisionedQueue(
        QueueRegistration registration,
        QueueOptions options,
        QueueConsumerOptions consumerOptions,
        Func<ServiceBusAdministrationClient> getClient,
        string entityName
    )
    {
        _registration = registration;
        _options = options;
        _consumerOptions = consumerOptions;
        _getClient = getClient;
        EntityName = entityName;
    }

    public EntityKind Kind => EntityKind.Queue;

    public string LogicalEntityName => _registration.LogicalEntityName;

    public string EntityName { get; }

    public async Task<bool> ExistsAsync(CancellationToken cancellationToken)
    {
        return await _getClient().QueueExistsAsync(EntityName, cancellationToken);
    }

    public async Task CreateAsync(CancellationToken cancellationToken)
    {
        await _getClient().CreateQueueAsync(BuildCreateOptions(), cancellationToken);
    }

    public async Task DeleteAsync(CancellationToken cancellationToken)
    {
        await _getClient().DeleteQueueAsync(EntityName, cancellationToken);
    }

    private CreateQueueOptions BuildCreateOptions()
    {
        CreateQueueOptions createOptions = new(EntityName)
        {
            MaxDeliveryCount = _options.MaxDeliveryCount,
            RequiresSession = _consumerOptions.SessionsEnabled
        };
        if (_options.DuplicateDetectionWindow > TimeSpan.Zero)
        {
            createOptions.RequiresDuplicateDetection = true;
            createOptions.DuplicateDetectionHistoryTimeWindow = _options.DuplicateDetectionWindow;
        }

        _registration.ConfigureCreateOptions(createOptions);

        return createOptions;
    }
}
