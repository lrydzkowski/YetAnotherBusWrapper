using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Sample.Api.ServiceBus;

internal sealed class MessageTypeJsonSerializer : IMessageSerializer
{
    private const string DeserializationFailedReason = "DeserializationFailed";
    private const string JsonContentType = "application/json";
    private const string MessageTypePropertyName = "messageType";

    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public MessageTypeJsonSerializer(IOptions<MessageSerializerOptions> options)
    {
        _jsonSerializerOptions = options.Value.JsonSerializerOptions;
    }

    public ServiceBusMessage Serialize<TMessage>(TMessage message)
    {
        return new ServiceBusMessage(BinaryData.FromObjectAsJson(message, _jsonSerializerOptions))
        {
            ContentType = JsonContentType,
            ApplicationProperties =
            {
                [MessageTypePropertyName] = typeof(TMessage).Name
            }
        };
    }

    public TMessage Deserialize<TMessage>(ServiceBusReceivedMessage message)
    {
        TMessage? deserializedMessage = DeserializeBody<TMessage>(message);
        if (deserializedMessage is null)
        {
            throw new DeadLetterException(
                DeserializationFailedReason,
                $"The message body deserialized to null for message type '{typeof(TMessage).Name}'."
            );
        }

        return deserializedMessage;
    }

    private TMessage? DeserializeBody<TMessage>(ServiceBusReceivedMessage message)
    {
        try
        {
            return message.Body.ToObjectFromJson<TMessage>(_jsonSerializerOptions);
        }
        catch (JsonException exception)
        {
            throw new DeadLetterException(
                DeserializationFailedReason,
                $"The message body is not valid JSON for message type '{typeof(TMessage).Name}'.",
                exception
            );
        }
    }
}
