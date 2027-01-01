using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Provisioning;

internal sealed class ProvisionedSubscription : IProvisionedEntity
{
    private readonly Func<ServiceBusAdministrationClient> _getAdministrationClient;
    private readonly SubscriptionOptions _options;
    private readonly SubscriptionRegistration _registration;
    private readonly string _subscriptionName;
    private readonly string _topicName;

    public ProvisionedSubscription(
        SubscriptionRegistration registration,
        SubscriptionOptions options,
        Func<ServiceBusAdministrationClient> getAdministrationClient,
        string topicName,
        string subscriptionName
    )
    {
        _registration = registration;
        _options = options;
        _getAdministrationClient = getAdministrationClient;
        _topicName = topicName;
        _subscriptionName = subscriptionName;
    }

    public EntityKind Kind => EntityKind.Subscription;

    public string LogicalEntityName => _registration.LogicalEntityName;

    public string EntityName => $"{_topicName}/{_subscriptionName}";

    public async Task<bool> ExistsAsync(CancellationToken cancellationToken)
    {
        return await _getAdministrationClient()
            .SubscriptionExistsAsync(_topicName, _subscriptionName, cancellationToken);
    }

    public async Task<TimeSpan> CreateAndGetAutoDeleteOnIdleAsync(CancellationToken cancellationToken)
    {
        CreateSubscriptionOptions createOptions = BuildCreateOptions();
        await _getAdministrationClient().CreateSubscriptionAsync(createOptions, cancellationToken);

        return createOptions.AutoDeleteOnIdle;
    }

    public async Task DeleteAsync(CancellationToken cancellationToken)
    {
        await _getAdministrationClient().DeleteSubscriptionAsync(_topicName, _subscriptionName, cancellationToken);
    }

    private CreateSubscriptionOptions BuildCreateOptions()
    {
        CreateSubscriptionOptions createOptions = new(_topicName, _subscriptionName)
        {
            MaxDeliveryCount = _options.MaxDeliveryCount,
            RequiresSession = _options.SessionsEnabled
        };
        _registration.ConfigureCreateOptions(createOptions);

        return createOptions;
    }
}
