using System.Text.Json;
using YetAnotherBusWrapper.Serialization;

namespace YetAnotherBusWrapper.Options;

public sealed class MessageSerializerOptions
{
    public JsonSerializerOptions JsonSerializerOptions { get; } = JsonMessageSerializer.CreateDefaultOptions();
}
