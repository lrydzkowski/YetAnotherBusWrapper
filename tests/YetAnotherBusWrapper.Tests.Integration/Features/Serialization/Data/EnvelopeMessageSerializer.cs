using System.Text.Json;
using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Serialization.Data;

internal sealed class EnvelopeMessageSerializer : IMessageSerializer
{
    private const string EnvelopeContentType = "application/vnd.envelope+json";

    private static readonly JsonSerializerOptions JsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public ServiceBusMessage Serialize<TMessage>(TMessage message)
    {
        Envelope<TMessage> envelope = new(message);

        return new ServiceBusMessage(BinaryData.FromObjectAsJson(envelope, JsonSerializerOptions))
        {
            ContentType = EnvelopeContentType
        };
    }

    public TMessage Deserialize<TMessage>(ServiceBusReceivedMessage message)
    {
        if (message.ContentType != EnvelopeContentType)
        {
            throw new InvalidOperationException(
                $"Message '{message.MessageId}' has content type '{message.ContentType}' instead of '{EnvelopeContentType}'."
            );
        }

        Envelope<TMessage>? envelope = message.Body.ToObjectFromJson<Envelope<TMessage>>(JsonSerializerOptions);
        if (envelope is null || envelope.Payload is null)
        {
            throw new InvalidOperationException($"Message '{message.MessageId}' has no envelope payload.");
        }

        return envelope.Payload;
    }

    private sealed record Envelope<TMessage>(TMessage Payload);
}
