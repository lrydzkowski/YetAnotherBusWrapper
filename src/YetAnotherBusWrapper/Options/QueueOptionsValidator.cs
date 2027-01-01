using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;

namespace YetAnotherBusWrapper.Options;

internal sealed class QueueOptionsValidator : IValidateOptions<QueueOptions>
{
    public ValidateOptionsResult Validate(string? name, QueueOptions options)
    {
        string entity = $"Queue '{name}'";
        List<string> disabledHealthStatusFailures =
        [
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(QueueOptions.DisabledHealthStatus),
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
                EntityKind.Queue,
                entity,
                nameof(QueueOptions.QueueName),
                options.QueueName,
                name
            ),
            .. OptionValueRules.GetMaxDeliveryCountFailures(entity, options.MaxDeliveryCount),
            .. OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow),
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(QueueOptions.HealthCheck),
                options.HealthCheck
            ),
            .. disabledHealthStatusFailures
        ];

        return OptionValueRules.ToValidationResult(failures);
    }
}
