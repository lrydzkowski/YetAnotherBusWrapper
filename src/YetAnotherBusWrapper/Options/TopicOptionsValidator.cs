using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Options;

internal sealed class TopicOptionsValidator : IValidateOptions<TopicOptions>
{
    public ValidateOptionsResult Validate(string? name, TopicOptions options)
    {
        if (!options.Enabled)
        {
            return ValidateOptionsResult.Skip;
        }

        string entity = $"Topic '{name}'";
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
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(TopicOptions.DisabledHealthStatus),
                options.DisabledHealthStatus
            )
        ];

        return OptionValueRules.ToValidationResult(failures);
    }
}
