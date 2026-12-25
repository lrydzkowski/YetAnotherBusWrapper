using Microsoft.AspNetCore.Http.HttpResults;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.LoadTests.Common.Messages;

namespace YetAnotherBusWrapper.LoadTests.SenderApi;

public static class SendMessageEndpoints
{
    private const char PayloadCharacter = 'x';

    public static IEndpointRouteBuilder MapSendMessageEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/messages/queue", SendQueueMessageAsync);
        endpoints.MapPost("/messages/topic", SendTopicMessageAsync);

        return endpoints;
    }

    private static async Task<Accepted> SendQueueMessageAsync(
        SendMessageRequest request,
        IMessageSender<QueueTestMessage> sender,
        TimeProvider timeProvider,
        CancellationToken cancellationToken
    )
    {
        QueueTestMessage message = new(timeProvider.GetUtcNow(), CreatePayload(request));
        await sender.SendAsync(message, cancellationToken: cancellationToken);

        return TypedResults.Accepted((string?)null);
    }

    private static async Task<Accepted> SendTopicMessageAsync(
        SendMessageRequest request,
        IMessageSender<TopicTestMessage> sender,
        TimeProvider timeProvider,
        CancellationToken cancellationToken
    )
    {
        TopicTestMessage message = new(timeProvider.GetUtcNow(), CreatePayload(request));
        await sender.SendAsync(message, cancellationToken: cancellationToken);

        return TypedResults.Accepted((string?)null);
    }

    private static string CreatePayload(SendMessageRequest request)
    {
        return new string(PayloadCharacter, request.PayloadSizeBytes);
    }
}
