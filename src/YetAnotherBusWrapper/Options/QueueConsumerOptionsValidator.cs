using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class QueueConsumerOptionsValidator : IValidateOptions<QueueConsumerOptions>
{
    private readonly IOptionsMonitor<QueueOptions> _queueOptions;

    public QueueConsumerOptionsValidator(IOptionsMonitor<QueueOptions> queueOptions)
    {
        _queueOptions = queueOptions;
    }

    public ValidateOptionsResult Validate(string? name, QueueConsumerOptions options)
    {
        if (IsQueueValidAndDisabled(name))
        {
            return ValidateOptionsResult.Skip;
        }

        List<string> failures =
            [.. OptionValueRules.GetConsumerProcessingFailures($"Queue consumer '{name}'", options)];

        return OptionValueRules.ToValidationResult(failures);
    }

    private bool IsQueueValidAndDisabled(string? name)
    {
        if (name is null)
        {
            return false;
        }

        try
        {
            return !_queueOptions.Get(name).Enabled;
        }
        catch (OptionsValidationException)
        {
            return false;
        }
    }
}
