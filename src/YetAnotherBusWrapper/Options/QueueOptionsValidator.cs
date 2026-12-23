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
            OptionValueRules.GetAuthenticationFailures(
                entity,
                options.ConnectionString,
                options.FullyQualifiedNamespace,
                options.Credential
            )
        );
        failures.AddRange(
            OptionValueRules.GetAdministrationAuthenticationFailures(
                entity,
                options.FullyQualifiedNamespace,
                options.AdministrationConnectionString,
                options.AdministrationCredential
            )
        );
        if (string.IsNullOrWhiteSpace(options.QueueName))
        {
            failures.Add($"Queue '{name}' requires {nameof(QueueOptions.QueueName)}.");
        }

        failures.AddRange(OptionValueRules.GetMaxDeliveryCountFailures(entity, options.MaxDeliveryCount));
        failures.AddRange(
            OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow)
        );
        failures.AddRange(OptionValueRules.GetTransportTypeFailures(entity, options.TransportType));
        failures.AddRange(OptionValueRules.GetClientRetryFailures(entity, options.ClientRetry));

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
