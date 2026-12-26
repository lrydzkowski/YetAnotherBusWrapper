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
            .. OptionValueRules.GetTransportTypeFailures(description, options.TransportType),
            .. OptionValueRules.GetClientRetryFailures(description, options.ClientRetry)
        ];

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private bool IsUsedByEnabledEntity(string namespaceName)
    {
        return _registry.Queues.Any(queue => IsUsedByEnabledQueue(namespaceName, queue))
            || _registry.Topics.Any(topic => IsUsedByEnabledTopic(namespaceName, topic));
    }

    private bool IsUsedByEnabledQueue(string namespaceName, QueueRegistration registration)
    {
        return IsUsedByEnabledEntity(
            namespaceName,
            registration,
            () => _queueOptionsFactory.Create(registration.LogicalEntityName).Enabled
        );
    }

    private bool IsUsedByEnabledTopic(string namespaceName, TopicRegistration registration)
    {
        return IsUsedByEnabledEntity(
            namespaceName,
            registration,
            () => _topicOptionsFactory.Create(registration.LogicalEntityName).Enabled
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
