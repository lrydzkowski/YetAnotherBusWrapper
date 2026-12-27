using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data;

internal sealed class DeadLetteringMessageSerializer : IMessageSerializer
{
    public ServiceBusMessage Serialize<TMessage>(TMessage message)
    {
        throw new NotSupportedException("This serializer is only used to receive messages in these tests.");
    }

    public TMessage Deserialize<TMessage>(ServiceBusReceivedMessage message)
    {
        throw new DeadLetterException("UnsupportedSchema", "The schema version isn't supported.");
    }
}
