using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RetriesAndDeadLettering.Data;

internal sealed class ThrowingMessageSerializer : IMessageSerializer
{
    public ServiceBusMessage Serialize<TMessage>(TMessage message)
    {
        throw new NotSupportedException("This serializer is only used to receive messages in these tests.");
    }

    public TMessage Deserialize<TMessage>(ServiceBusReceivedMessage message)
    {
        throw new InvalidOperationException("The serializer is unavailable.");
    }
}
