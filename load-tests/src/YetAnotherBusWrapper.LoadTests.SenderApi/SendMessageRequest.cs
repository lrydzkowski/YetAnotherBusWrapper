using System.ComponentModel.DataAnnotations;

namespace YetAnotherBusWrapper.LoadTests.SenderApi;

public sealed class SendMessageRequest
{
    [Range(0, 200_000)]
    public int PayloadSizeBytes { get; init; } = 1024;
}
