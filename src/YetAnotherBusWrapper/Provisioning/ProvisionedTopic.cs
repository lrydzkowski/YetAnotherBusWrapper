using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class ProvisionedTopic : IProvisionedEntity
{
    private readonly ServiceBusAdministrationClient _client;
    private readonly TopicOptions _options;
    private readonly TopicRegistration _registration;

    public ProvisionedTopic(
        TopicRegistration registration,
        TopicOptions options,
        ServiceBusAdministrationClient client,
        string entityName
    )
    {
        _registration = registration;
        _options = options;
        _client = client;
        EntityName = entityName;
    }

    public EntityKind Kind => EntityKind.Topic;

    public string LogicalEntityName => _registration.LogicalEntityName;

    public string EntityName { get; }

    public async Task<bool> ExistsAsync(CancellationToken cancellationToken)
    {
        return await _client.TopicExistsAsync(EntityName, cancellationToken);
    }

    public async Task CreateAsync(CancellationToken cancellationToken)
    {
        await _client.CreateTopicAsync(BuildCreateOptions(), cancellationToken);
    }

    public async Task DeleteAsync(CancellationToken cancellationToken)
    {
        await _client.DeleteTopicAsync(EntityName, cancellationToken);
    }

    private CreateTopicOptions BuildCreateOptions()
    {
        CreateTopicOptions createOptions = new(EntityName);
        if (_options.DuplicateDetectionWindow > TimeSpan.Zero)
        {
            createOptions.RequiresDuplicateDetection = true;
            createOptions.DuplicateDetectionHistoryTimeWindow = _options.DuplicateDetectionWindow;
        }

        _registration.ConfigureCreateOptions(createOptions);

        return createOptions;
    }
}
