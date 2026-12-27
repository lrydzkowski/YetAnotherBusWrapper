using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class ShutdownOptionsValidator : IValidateOptions<ShutdownOptions>
{
    public ValidateOptionsResult Validate(string? name, ShutdownOptions options)
    {
        List<string> failures =
        [
            .. OptionValueRules.GetShutdownTimeoutFailures(
                nameof(ShutdownOptions.ConsumerStopTimeout),
                options.ConsumerStopTimeout
            ),
            .. OptionValueRules.GetShutdownTimeoutFailures(
                nameof(ShutdownOptions.EntityDeletionTimeout),
                options.EntityDeletionTimeout
            )
        ];

        return OptionValueRules.ToValidationResult(failures);
    }
}
