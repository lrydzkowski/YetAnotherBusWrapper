using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Tests.Integration.Common.Services;

internal sealed class SendResultConverter : WriteOnlyJsonConverter<SendResult>
{
    public override void Write(VerifyJsonWriter writer, SendResult result)
    {
        writer.WriteStartObject();
        writer.WriteMember(result, result.Status, nameof(SendResult.Status));
        writer.WriteMember(result, result.MessageIds, nameof(SendResult.MessageIds));
        if (result.OversizedMessageIndexes.Count > 0)
        {
            writer.WriteMember(
                result,
                result.OversizedMessageIndexes,
                nameof(SendResult.OversizedMessageIndexes)
            );
        }

        writer.WriteEndObject();
    }
}
