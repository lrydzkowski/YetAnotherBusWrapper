using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class SubscriptionOptionsValidator : IValidateOptions<SubscriptionOptions>
{
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly IOptionsMonitor<TopicOptions> _topicOptions;

    public SubscriptionOptionsValidator(
        YetAnotherBusWrapperRegistry registry,
        IOptionsMonitor<TopicOptions> topicOptions
    )
    {
        _registry = registry;
        _topicOptions = topicOptions;
    }

    public ValidateOptionsResult Validate(string? name, SubscriptionOptions options)
    {
        SubscriptionRegistration? registration = name is null ? null : _registry.FindSubscription(name);
        if (!options.Enabled || IsTopicValidAndDisabled(registration))
        {
            return ValidateOptionsResult.Skip;
        }

        string entity = $"Subscription '{name}'";
        List<string> failures =
        [
            .. OptionValueRules.GetEntityNameFailures(
                EntityKind.Subscription,
                entity,
                nameof(SubscriptionOptions.SubscriptionName),
                options.SubscriptionName,
                registration?.SubscriptionLogicalName
            ),
            .. OptionValueRules.GetMaxDeliveryCountFailures(entity, options.MaxDeliveryCount),
            .. OptionValueRules.GetConsumerProcessingFailures(entity, options),
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(SubscriptionOptions.HealthCheck),
                options.HealthCheck
            ),
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(SubscriptionOptions.DisabledHealthStatus),
                options.DisabledHealthStatus
            )
        ];

        return OptionValueRules.ToValidationResult(failures);
    }

    private bool IsTopicValidAndDisabled(SubscriptionRegistration? registration)
    {
        if (registration is null)
        {
            return false;
        }

        try
        {
            return !_topicOptions.Get(registration.TopicLogicalEntityName).Enabled;
        }
        catch (OptionsValidationException)
        {
            return false;
        }
    }
}
