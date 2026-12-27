using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Sending;

internal sealed class ServiceBusSenderFactory
{
    private readonly EntityClientProvider _clientProvider;
    private readonly EntityNameResolver _entityNameResolver;
    private readonly EntityOptionsStore _optionsStore;

    public ServiceBusSenderFactory(
        EntityOptionsStore optionsStore,
        EntityClientProvider clientProvider,
        EntityNameResolver entityNameResolver
    )
    {
        _optionsStore = optionsStore;
        _clientProvider = clientProvider;
        _entityNameResolver = entityNameResolver;
    }

    public SenderEntityState GetQueueState(string logicalEntityName)
    {
        QueueOptions options = _optionsStore.GetQueue(logicalEntityName);

        return new SenderEntityState(options.Enabled, options.BestEffort, options.MessageSerializer);
    }

    public SenderEntityState GetTopicState(string logicalEntityName)
    {
        TopicOptions options = _optionsStore.GetTopic(logicalEntityName);

        return new SenderEntityState(options.Enabled, options.BestEffort, options.MessageSerializer);
    }

    public ServiceBusSender CreateQueueSender(string logicalEntityName)
    {
        QueueOptions options = _optionsStore.GetQueue(logicalEntityName);
        ServiceBusClient client = _clientProvider.GetQueueClient(logicalEntityName);

        return client.CreateSender(_entityNameResolver.ResolveQueueName(options));
    }

    public ServiceBusSender CreateTopicSender(string logicalEntityName)
    {
        TopicOptions options = _optionsStore.GetTopic(logicalEntityName);
        ServiceBusClient client = _clientProvider.GetTopicClient(logicalEntityName);

        return client.CreateSender(_entityNameResolver.ResolveTopicName(options));
    }
}
