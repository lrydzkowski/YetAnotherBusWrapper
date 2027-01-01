using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Extensions;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper.Options;

internal sealed class NamespaceOptionsValidator : IValidateOptions<NamespaceOptions>
{
    private readonly IOptionsFactory<QueueOptions> _queueOptionsFactory;
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly IOptionsFactory<TopicOptions> _topicOptionsFactory;

    public NamespaceOptionsValidator(
        YetAnotherBusWrapperRegistry registry,
        IOptionsFactory<QueueOptions> queueOptionsFactory,
        IOptionsFactory<TopicOptions> topicOptionsFactory
    )
    {
        _registry = registry;
        _queueOptionsFactory = queueOptionsFactory;
        _topicOptionsFactory = topicOptionsFactory;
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
                queue => IsUsedByEnabledEntity(
                    namespaceName,
                    queue,
                    () => _queueOptionsFactory.Create(queue.LogicalEntityName).Enabled
                )
            )
            || _registry.Topics.Any(
                topic => IsUsedByEnabledEntity(
                    namespaceName,
                    topic,
                    () => _topicOptionsFactory.Create(topic.LogicalEntityName).Enabled
                )
            );
    }

    private static bool IsUsedByEnabledEntity(
        string namespaceName,
        IEntityRegistration registration,
        Func<bool> isEnabled
    )
    {
        if (!registration.GetNamespaceName().EqualsOrdinal(namespaceName))
        {
            return false;
        }

        try
        {
            return isEnabled();
        }
        catch (OptionsValidationException)
        {
            return true;
        }
    }
}
