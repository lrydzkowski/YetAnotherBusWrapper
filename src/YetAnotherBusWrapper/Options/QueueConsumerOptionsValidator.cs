using Microsoft.Extensions.Options;

namespace YetAnotherBusWrapper.Options;

internal sealed class QueueConsumerOptionsValidator : IValidateOptions<QueueConsumerOptions>
{
    private readonly EntityEnabledReader _entityEnabledReader;

    public QueueConsumerOptionsValidator(EntityEnabledReader entityEnabledReader)
    {
        _entityEnabledReader = entityEnabledReader;
    }

    public ValidateOptionsResult Validate(string? name, QueueConsumerOptions options)
    {
        if (name is not null && !_entityEnabledReader.IsQueueEnabled(name))
        {
            return ValidateOptionsResult.Skip;
        }

        List<string> failures =
            [.. OptionValueRules.GetConsumerProcessingFailures($"Queue consumer '{name}'", options)];

        return OptionValueRules.ToValidationResult(failures);
    }
}
