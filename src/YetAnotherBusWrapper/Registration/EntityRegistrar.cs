using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Registration;

internal sealed class EntityRegistrar
{
    private readonly YetAnotherBusWrapperRegistry _registry;
    private readonly IServiceCollection _services;

    public EntityRegistrar(IServiceCollection services, YetAnotherBusWrapperRegistry registry)
    {
        _services = services;
        _registry = registry;
    }

    public OptionsBuilder<NamespaceOptions> AddNamespace(string name)
    {
        _registry.AddNamespace(name);

        return _services.AddOptions<NamespaceOptions>(name).ValidateOnStart();
    }

    public QueueBuilder<TMessage> AddQueue<TMessage>(string logicalEntityName)
    {
        QueueBuilder<TMessage> queue = new(
            this,
            logicalEntityName,
            _services.AddOptions<QueueOptions>(logicalEntityName)
        );
        _registry.AddQueue(
            new QueueRegistration(
                typeof(TMessage),
                logicalEntityName,
                queue.GetNamespaceName,
                queue.ApplyCreateOptions
            )
        );
        AddSender<TMessage>(
            EntityKind.Queue,
            logicalEntityName,
            senderFactory => senderFactory.GetQueueState(logicalEntityName),
            senderFactory => senderFactory.CreateQueueSender(logicalEntityName),
            queue.ApplyMessageChanges
        );
        queue.Options.ValidateOnStart();

        return queue;
    }

    public TopicBuilder<TMessage> AddTopic<TMessage>(string logicalEntityName)
    {
        TopicBuilder<TMessage> topic = new(
            this,
            logicalEntityName,
            _services.AddOptions<TopicOptions>(logicalEntityName)
        );
        _registry.AddTopic(
            new TopicRegistration(
                typeof(TMessage),
                logicalEntityName,
                topic.GetNamespaceName,
                topic.ApplyCreateOptions
            )
        );
        AddSender<TMessage>(
            EntityKind.Topic,
            logicalEntityName,
            senderFactory => senderFactory.GetTopicState(logicalEntityName),
            senderFactory => senderFactory.CreateTopicSender(logicalEntityName),
            topic.ApplyMessageChanges
        );
        topic.Options.ValidateOnStart();

        return topic;
    }

    public OptionsBuilder<QueueConsumerOptions> AddQueueConsumer<TConsumer, TMessage>(string queueLogicalEntityName)
        where TConsumer : class, IMessageConsumer<TMessage>
    {
        _registry.AddQueueConsumer(queueLogicalEntityName, typeof(TConsumer));
        AddConsumer<TConsumer, TMessage>(
            EntityKind.Queue,
            queueLogicalEntityName,
            processorFactory => processorFactory.IsQueueEnabled(queueLogicalEntityName),
            processorFactory => processorFactory.GetQueueSerializer(queueLogicalEntityName),
            (processorFactory, handlers) => processorFactory.CreateQueueProcessor(queueLogicalEntityName, handlers)
        );

        return _services.AddOptions<QueueConsumerOptions>(queueLogicalEntityName).ValidateOnStart();
    }

    public SubscriptionBuilder AddSubscription<TConsumer, TMessage>(
        string topicLogicalEntityName,
        string subscriptionLogicalName,
        Func<string> getNamespaceName
    )
        where TConsumer : class, IMessageConsumer<TMessage>
    {
        string logicalEntityName = SubscriptionRegistration.GetLogicalEntityName(
            topicLogicalEntityName,
            subscriptionLogicalName
        );
        SubscriptionBuilder subscription = new(_services.AddOptions<SubscriptionOptions>(logicalEntityName));
        _registry.AddSubscription(
            new SubscriptionRegistration(
                topicLogicalEntityName,
                subscriptionLogicalName,
                getNamespaceName,
                subscription.ApplyCreateOptions
            )
        );
        AddConsumer<TConsumer, TMessage>(
            EntityKind.Subscription,
            logicalEntityName,
            processorFactory => processorFactory.IsSubscriptionEnabled(topicLogicalEntityName, logicalEntityName),
            processorFactory => processorFactory.GetTopicSerializer(topicLogicalEntityName),
            (processorFactory, handlers) => processorFactory.CreateSubscriptionProcessor(
                topicLogicalEntityName,
                logicalEntityName,
                handlers
            )
        );
        subscription.Options.ValidateOnStart();

        return subscription;
    }

    private void AddSender<TMessage>(
        EntityKind entityKind,
        string logicalEntityName,
        Func<ServiceBusSenderFactory, SenderEntityState> getEntityState,
        Func<ServiceBusSenderFactory, ServiceBusSender> createSender,
        Action<ServiceBusMessage, TMessage> configureMessage
    )
    {
        _services.AddKeyedSingleton<IMessageSender<TMessage>>(
            logicalEntityName,
            (serviceProvider, _) => new MessageSender<TMessage>(
                entityKind,
                logicalEntityName,
                () => getEntityState(serviceProvider.GetRequiredService<ServiceBusSenderFactory>()),
                () => createSender(serviceProvider.GetRequiredService<ServiceBusSenderFactory>()),
                serviceProvider.GetRequiredService<IMessageSerializer>(),
                configureMessage,
                serviceProvider.GetRequiredService<ILogger<MessageSender<TMessage>>>()
            )
        );
        AddUnkeyedSender<TMessage>();
    }

    private void AddUnkeyedSender<TMessage>()
    {
        bool unkeyedSenderIsRegistered = _registry.GetSenderKeys(typeof(TMessage)).Count > 1;
        if (unkeyedSenderIsRegistered)
        {
            return;
        }

        _services.AddSingleton<IMessageSender<TMessage>>(
            serviceProvider => serviceProvider.GetRequiredKeyedService<IMessageSender<TMessage>>(
                _registry.GetSingleSenderKey(typeof(TMessage))
            )
        );
    }

    private void AddConsumer<TConsumer, TMessage>(
        EntityKind entityKind,
        string logicalEntityName,
        Func<ServiceBusProcessorFactory, bool> isEntityEnabled,
        Func<ServiceBusProcessorFactory, IMessageSerializer?> getEntitySerializer,
        Func<ServiceBusProcessorFactory, ProcessorHandlers, IProcessorAdapter> createProcessor
    )
        where TConsumer : class, IMessageConsumer<TMessage>
    {
        ConsumerRegistration registration = new(typeof(TMessage), typeof(TConsumer), logicalEntityName);
        _services.TryAddScoped<TConsumer>();
        _services.AddSingleton<IConsumerProcessor>(
            serviceProvider => new ConsumerProcessor(
                entityKind,
                logicalEntityName,
                () => isEntityEnabled(serviceProvider.GetRequiredService<ServiceBusProcessorFactory>()),
                handlers => createProcessor(serviceProvider.GetRequiredService<ServiceBusProcessorFactory>(), handlers),
                new ReceivedMessageDispatcher<TMessage>(
                    registration,
                    () => getEntitySerializer(serviceProvider.GetRequiredService<ServiceBusProcessorFactory>()),
                    serviceProvider.GetRequiredService<IMessageSerializer>(),
                    serviceProvider.GetRequiredService<ILogger<ReceivedMessageDispatcher<TMessage>>>()
                ),
                serviceProvider.GetRequiredService<IServiceScopeFactory>(),
                serviceProvider.GetRequiredService<ILogger<ConsumerProcessor>>()
            )
        );
    }
}
