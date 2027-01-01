using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper;

public sealed class TopicBuilder<TMessage>
{
    private readonly string _logicalEntityName;
    private readonly EntityRegistrar _registrar;
    private Action<CreateTopicOptions>? _configureCreateOptions;
    private Action<ServiceBusMessage, TMessage>? _configureMessage;
    private string _namespaceName = NamespaceNames.Default;

    internal TopicBuilder(
        EntityRegistrar registrar,
        string logicalEntityName,
        OptionsBuilder<TopicOptions> options
    )
    {
        _registrar = registrar;
        _logicalEntityName = logicalEntityName;
        Options = options;
    }

    public OptionsBuilder<TopicOptions> Options { get; }

    public TopicBuilder<TMessage> UseNamespace(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _namespaceName = name;

        return this;
    }

    public TopicBuilder<TMessage> ConfigureMessage(Action<ServiceBusMessage, TMessage> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _configureMessage += configure;

        return this;
    }

    public TopicBuilder<TMessage> ConfigureCreateOptions(Action<CreateTopicOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _configureCreateOptions += configure;

        return this;
    }

    public TopicBuilder<TMessage> AddSubscription<TConsumer>(
        string subscriptionLogicalName,
        Action<SubscriptionBuilder>? configure = null
    )
        where TConsumer : class, IMessageConsumer<TMessage>
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subscriptionLogicalName);
        EnsureSubscriptionNameHasNoSlash(subscriptionLogicalName);

        SubscriptionBuilder subscription = _registrar.AddSubscription<TConsumer, TMessage>(
            _logicalEntityName,
            subscriptionLogicalName,
            GetNamespaceName
        );
        configure?.Invoke(subscription);

        return this;
    }

    internal string GetNamespaceName()
    {
        return _namespaceName;
    }

    internal void ApplyMessageChanges(ServiceBusMessage serviceBusMessage, TMessage message)
    {
        _configureMessage?.Invoke(serviceBusMessage, message);
    }

    internal void ApplyCreateOptions(CreateTopicOptions createOptions)
    {
        _configureCreateOptions?.Invoke(createOptions);
    }

    private void EnsureSubscriptionNameHasNoSlash(string subscriptionLogicalName)
    {
        if (!subscriptionLogicalName.Contains('/'))
        {
            return;
        }

        throw new ArgumentException(
            $"Subscription '{subscriptionLogicalName}' can't be registered for topic '{_logicalEntityName}' because "
            + "the logical name of a subscription can't contain '/'.",
            nameof(subscriptionLogicalName)
        );
    }
}
