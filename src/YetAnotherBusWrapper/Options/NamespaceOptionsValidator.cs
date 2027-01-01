using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class NamespaceOptionsValidator : IValidateOptions<NamespaceOptions>
{
    private readonly EntityEnabledReader _entityEnabledReader;
    private readonly YetAnotherBusWrapperRegistry _registry;

    public NamespaceOptionsValidator(
        YetAnotherBusWrapperRegistry registry,
        EntityEnabledReader entityEnabledReader
    )
    {
        _registry = registry;
        _entityEnabledReader = entityEnabledReader;
    }

    public ValidateOptionsResult Validate(string? name, NamespaceOptions options)
    {
        string namespaceName = name ?? NamespaceNames.Default;
        if (!IsUsedByEnabledEntity(namespaceName))
        {
            return ValidateOptionsResult.Skip;
        }

        string description = namespaceName.EqualsOrdinal(NamespaceNames.Default)
            ? "Default namespace"
            : $"Namespace '{namespaceName}'";
        List<string> failures =
        [
            .. OptionValueRules.GetAuthenticationFailures(
                description,
                options.ConnectionString,
                options.FullyQualifiedNamespace,
                options.Credential
            ),
            .. OptionValueRules.GetAdministrationAuthenticationFailures(
                description,
                options.FullyQualifiedNamespace,
                options.AdministrationConnectionString,
                options.AdministrationCredential
            ),
            .. OptionValueRules.GetUndefinedValueFailures(
                description,
                nameof(NamespaceOptions.TransportType),
                options.TransportType
            ),
            .. OptionValueRules.GetClientRetryFailures(description, options.ClientRetry)
        ];

        return OptionValueRules.ToValidationResult(failures);
    }

    private bool IsUsedByEnabledEntity(string namespaceName)
    {
        return _registry.Queues.Any(
                queue => queue.GetNamespaceName().EqualsOrdinal(namespaceName)
                    && _entityEnabledReader.IsQueueEnabled(queue.LogicalEntityName)
            )
            || _registry.Topics.Any(
                topic => topic.GetNamespaceName().EqualsOrdinal(namespaceName)
                    && _entityEnabledReader.IsTopicEnabled(topic.LogicalEntityName)
            );
    }
}
