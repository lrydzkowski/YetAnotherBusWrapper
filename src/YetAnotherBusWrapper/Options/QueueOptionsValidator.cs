using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class QueueOptionsValidator : IValidateOptions<QueueOptions>
{
    public ValidateOptionsResult Validate(string? name, QueueOptions options)
    {
        if (!options.Enabled)
        {
            return ValidateOptionsResult.Skip;
        }

        string entity = $"Queue '{name}'";
        List<string> failures = [];
        failures.AddRange(
            OptionValueRules.GetEntityNameFailures(entity, nameof(QueueOptions.QueueName), options.QueueName)
        );
        failures.AddRange(OptionValueRules.GetMaxDeliveryCountFailures(entity, options.MaxDeliveryCount));
        failures.AddRange(
            OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow)
        );

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
