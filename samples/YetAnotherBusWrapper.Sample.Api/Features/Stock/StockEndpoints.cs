using Microsoft.AspNetCore.Http.HttpResults;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Sample.Api.ServiceBus;

namespace YetAnotherBusWrapper.Sample.Api.Features.Stock;

internal static class StockEndpoints
{
    public static void MapStockEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/stock/{region}", ChangeStockAsync);
    }

    private static async Task<Results<Ok<SendResult>, ProblemHttpResult>> ChangeStockAsync(
        string region,
        ChangeStockRequest request,
        [FromKeyedServices(LogicalEntityNames.Queues.StockEu)] IMessageSender<StockChanged> euSender,
        [FromKeyedServices(LogicalEntityNames.Queues.StockUs)] IMessageSender<StockChanged> usSender,
        CancellationToken cancellationToken
    )
    {
        IMessageSender<StockChanged>? sender = region switch
        {
            StockRegions.Eu => euSender,
            StockRegions.Us => usSender,
            _ => null
        };
        if (sender is null)
        {
            return TypedResults.Problem(
                $"Unknown region '{region}'. Use '{StockRegions.Eu}' or '{StockRegions.Us}'.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        SendResult result = await sender.SendAsync(
            new StockChanged(region, request.ProductId, request.QuantityChange, request.Reason),
            cancellationToken: cancellationToken
        );

        return TypedResults.Ok(result);
    }
}

internal sealed record ChangeStockRequest(string ProductId, int QuantityChange, StockChangeReason Reason);
