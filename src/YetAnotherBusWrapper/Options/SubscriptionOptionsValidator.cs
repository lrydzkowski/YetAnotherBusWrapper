using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class SubscriptionOptionsValidator : IValidateOptions<SubscriptionOptions>
{
    private readonly EntityEnabledReader _entityEnabledReader;
    private readonly YetAnotherBusWrapperRegistry _registry;

    public SubscriptionOptionsValidator(
        YetAnotherBusWrapperRegistry registry,
        EntityEnabledReader entityEnabledReader
    )
    {
        _registry = registry;
        _entityEnabledReader = entityEnabledReader;
    }

    public ValidateOptionsResult Validate(string? name, SubscriptionOptions options)
    {
        SubscriptionRegistration? registration = name is null ? null : _registry.FindSubscription(name);
        string entity = $"Subscription '{name}'";
        List<string> disabledHealthStatusFailures =
        [
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(SubscriptionOptions.DisabledHealthStatus),
                options.DisabledHealthStatus
            )
        ];
        if (!options.Enabled || IsTopicDisabled(registration))
        {
            return OptionValueRules.ToValidationResult(disabledHealthStatusFailures);
        }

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
            .. disabledHealthStatusFailures
        ];

        return OptionValueRules.ToValidationResult(failures);
    }

    private bool IsTopicDisabled(SubscriptionRegistration? registration)
    {
        return registration is not null && !_entityEnabledReader.IsTopicEnabled(registration.TopicLogicalEntityName);
    }
}
