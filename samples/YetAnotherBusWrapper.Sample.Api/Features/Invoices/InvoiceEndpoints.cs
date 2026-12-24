using Microsoft.AspNetCore.Http.HttpResults;
using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Sample.Api.Features.Invoices;

internal static class InvoiceEndpoints
{
    public static void MapInvoiceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/invoices", IssueInvoiceAsync);
    }

    private static async Task<Results<Ok<SendResult>, ProblemHttpResult>> IssueInvoiceAsync(
        IssueInvoiceRequest request,
        IMessageSender<InvoiceIssued> sender,
        CancellationToken cancellationToken
    )
    {
        try
        {
            SendResult result = await sender.SendAsync(
                new InvoiceIssued(Guid.NewGuid().ToString(), request.CustomerId, request.Total),
                cancellationToken: cancellationToken
            );

            return TypedResults.Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}

internal sealed record IssueInvoiceRequest(string CustomerId, decimal Total);
