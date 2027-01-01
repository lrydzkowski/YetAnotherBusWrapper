using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Naming;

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
            .. OptionValueRules.GetUndefinedValueFailures(
                entity,
                nameof(QueueOptions.DisabledHealthStatus),
                options.DisabledHealthStatus
            )
        ];

        return OptionValueRules.ToValidationResult(failures);
    }
}
