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
        List<string> failures = [];
        failures.AddRange(
            OptionValueRules.GetEntityNameFailures(entity, nameof(TopicOptions.TopicName), options.TopicName)
        );
        failures.AddRange(
            OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow)
        );

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
