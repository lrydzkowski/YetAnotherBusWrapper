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
        if (string.IsNullOrWhiteSpace(options.TopicName))
        {
            failures.Add($"Topic '{name}' requires {nameof(TopicOptions.TopicName)}.");
        }

        failures.AddRange(
            OptionValueRules.GetDuplicateDetectionWindowFailures(entity, options.DuplicateDetectionWindow)
        );
        failures.AddRange(OptionValueRules.GetTransportTypeFailures(entity, options.TransportType));
        failures.AddRange(OptionValueRules.GetClientRetryFailures(entity, options.ClientRetry));

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
