using Microsoft.Extensions.Options;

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
            .. OptionValueRules.GetEntityNameFailures(entity, nameof(TopicOptions.TopicName), options.TopicName),
            .. OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow)
        ];

        return OptionValueRules.ToValidationResult(failures);
    }
}
