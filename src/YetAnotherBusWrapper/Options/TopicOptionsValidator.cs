using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Options;

internal sealed class TopicOptionsValidator : IValidateOptions<TopicOptions>
{
    public ValidateOptionsResult Validate(string? name, TopicOptions options)
    {
        string entity = $"Topic '{name}'";
        List<string> disabledHealthStatusFailures =
        [
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(TopicOptions.DisabledHealthStatus),
                options.DisabledHealthStatus
            )
        ];
        if (!options.Enabled)
        {
            return OptionValueRules.ToValidationResult(disabledHealthStatusFailures);
        }

        List<string> failures =
        [
            .. OptionValueRules.GetEntityNameFailures(
                EntityKind.Topic,
                entity,
                nameof(TopicOptions.TopicName),
                options.TopicName,
                name
            ),
            .. OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow),
            .. disabledHealthStatusFailures
        ];

        return OptionValueRules.ToValidationResult(failures);
    }
}
