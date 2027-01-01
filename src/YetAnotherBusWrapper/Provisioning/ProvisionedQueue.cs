using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class ProvisionedQueue : IProvisionedEntity
{
    private readonly QueueConsumerOptions _consumerOptions;
    private readonly Func<ServiceBusAdministrationClient> _getAdministrationClient;
    private readonly QueueOptions _options;
    private readonly QueueRegistration _registration;

    public ProvisionedQueue(
        QueueRegistration registration,
        QueueOptions options,
        QueueConsumerOptions consumerOptions,
        Func<ServiceBusAdministrationClient> getAdministrationClient,
        string entityName
    )
    {
        _registration = registration;
        _options = options;
        _consumerOptions = consumerOptions;
        _getAdministrationClient = getAdministrationClient;
        EntityName = entityName;
    }

    public EntityKind Kind => EntityKind.Queue;

    public string LogicalEntityName => _registration.LogicalEntityName;

    public string EntityName { get; }

    public async Task<bool> ExistsAsync(CancellationToken cancellationToken)
    {
        return await _getAdministrationClient().QueueExistsAsync(EntityName, cancellationToken);
    }

    public async Task<TimeSpan> CreateAndGetAutoDeleteOnIdleAsync(CancellationToken cancellationToken)
    {
        CreateQueueOptions createOptions = BuildCreateOptions();
        await _getAdministrationClient().CreateQueueAsync(createOptions, cancellationToken);

        return createOptions.AutoDeleteOnIdle;
    }

    public async Task DeleteAsync(CancellationToken cancellationToken)
    {
        await _getAdministrationClient().DeleteQueueAsync(EntityName, cancellationToken);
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
