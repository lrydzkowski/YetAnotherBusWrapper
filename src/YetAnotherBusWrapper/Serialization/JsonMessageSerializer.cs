using System.Text.Json;
using System.Text.Json.Serialization;
using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Serialization;

public sealed class JsonMessageSerializer : IMessageSerializer
{
    private const string DeserializationFailedReason = "DeserializationFailed";
    private const string JsonContentType = "application/json";

    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public JsonMessageSerializer(JsonSerializerOptions jsonSerializerOptions)
    {
        ArgumentNullException.ThrowIfNull(jsonSerializerOptions);

        _jsonSerializerOptions = jsonSerializerOptions;
    }

    public static JsonSerializerOptions CreateDefaultOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public ServiceBusMessage Serialize<TMessage>(TMessage message)
    {
        return new ServiceBusMessage(BinaryData.FromObjectAsJson(message, _jsonSerializerOptions))
        {
            ContentType = JsonContentType
        };
    }

    public TMessage Deserialize<TMessage>(ServiceBusReceivedMessage message)
    {
        TMessage? deserializedMessage = DeserializeBody<TMessage>(message);
        if (deserializedMessage is null)
        {
            throw new DeadLetterException(
                DeserializationFailedReason,
                $"The message body deserialized to null for message type '{typeof(TMessage).FullName}'."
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
                $"The message body is not valid JSON for message type '{typeof(TMessage).FullName}'.",
                exception
            );
        }
    }
}
