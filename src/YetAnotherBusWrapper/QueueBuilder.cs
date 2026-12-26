using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;

namespace YetAnotherBusWrapper;

public sealed class QueueBuilder<TMessage>
{
    private readonly string _logicalEntityName;
    private readonly EntityRegistrar _registrar;
    private Action<CreateQueueOptions>? _configureCreateOptions;
    private Action<ServiceBusMessage, TMessage>? _configureMessage;
    private string _namespaceName = NamespaceNames.Default;

    internal QueueBuilder(
        EntityRegistrar registrar,
        string logicalEntityName,
        OptionsBuilder<QueueOptions> options
    )
    {
        _registrar = registrar;
        _logicalEntityName = logicalEntityName;
        Options = options;
    }

    public OptionsBuilder<QueueOptions> Options { get; }

    public QueueBuilder<TMessage> UseNamespace(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _namespaceName = name;

        return this;
    }

    public QueueBuilder<TMessage> ConfigureMessage(Action<ServiceBusMessage, TMessage> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _configureMessage += configure;

        return this;
    }

    public QueueBuilder<TMessage> ConfigureCreateOptions(Action<CreateQueueOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        _configureCreateOptions += configure;

        return this;
    }

    public OptionsBuilder<QueueConsumerOptions> AddConsumer<TConsumer>()
        where TConsumer : class, IMessageConsumer<TMessage>
    {
        return _registrar.AddQueueConsumer<TConsumer, TMessage>(_logicalEntityName);
    }

    internal string GetNamespaceName()
    {
        return _namespaceName;
    }

    internal void ApplyMessageChanges(ServiceBusMessage serviceBusMessage, TMessage message)
    {
        _configureMessage?.Invoke(serviceBusMessage, message);
    }

    internal void ApplyCreateOptions(CreateQueueOptions createOptions)
    {
        _configureCreateOptions?.Invoke(createOptions);
    }
}
