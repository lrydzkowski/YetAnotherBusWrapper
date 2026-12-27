using Microsoft.AspNetCore.Http.HttpResults;
using YetAnotherBusWrapper.Abstractions;

namespace YetAnotherBusWrapper.Sample.Api.Features.Reports;

internal static class ReportEndpoints
{
    private const int MaxCount = 1000;
    private const int MaxOversizedPositions = 5;
    private const int OversizedContentLength = 1024 * 1024;

    public static void MapReportEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/reports", RequestReportsAsync);
    }

    private static async Task<Results<Ok<SendResult>, ValidationProblem, ProblemHttpResult>> RequestReportsAsync(
        RequestReportsRequest request,
        IMessageSender<ReportRequested> sender,
        TimeProvider timeProvider,
        CancellationToken cancellationToken
    )
    {
        Dictionary<string, string[]> errors = Validate(request);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        IReadOnlyCollection<ReportRequested> messages = CreateMessages(request);
        SendOptions? options = CreateSendOptions(request, timeProvider);
        try
        {
            SendResult result = await sender.SendAsync(messages, options, cancellationToken);

            return TypedResults.Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return TypedResults.Problem(exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    private static Dictionary<string, string[]> Validate(RequestReportsRequest request)
    {
        Dictionary<string, string[]> errors = [];
        if (request.Count is < 1 or > MaxCount)
        {
            errors[nameof(request.Count)] = [$"Count must be between 1 and {MaxCount}."];
        }

        if (request.DelaySeconds < 0)
        {
            errors[nameof(request.DelaySeconds)] = ["DelaySeconds must not be negative."];
        }

        string[] positionErrors = [.. ValidateOversizedPositions(request.OversizedPositions ?? [], request.Count)];
        if (positionErrors.Length > 0)
        {
            errors[nameof(request.OversizedPositions)] = positionErrors;
        }

        return errors;
    }

    private static IEnumerable<string> ValidateOversizedPositions(IReadOnlyList<int> positions, int count)
    {
        if (positions.Count > MaxOversizedPositions)
        {
            yield return $"OversizedPositions must not have more than {MaxOversizedPositions} positions.";
        }

        if (positions.Any(position => position < 0 || position >= count))
        {
            yield return "OversizedPositions must be zero-based positions lower than Count.";
        }

        if (positions.Distinct().Count() != positions.Count)
        {
            yield return "OversizedPositions must not contain duplicates.";
        }
    }

    private static List<ReportRequested> CreateMessages(RequestReportsRequest request)
    {
        IReadOnlyList<int> oversizedPositions = request.OversizedPositions ?? [];
        string? oversizedContent = oversizedPositions.Count > 0 ? new string('x', OversizedContentLength) : null;

        return
        [
            .. Enumerable.Range(0, request.Count)
                .Select(
                    position => new ReportRequested(
                        Guid.NewGuid().ToString(),
                        $"{request.Name} #{position + 1}",
                        oversizedPositions.Contains(position) ? oversizedContent : null
                    )
                )
        ];
    }

    private static SendOptions? CreateSendOptions(RequestReportsRequest request, TimeProvider timeProvider)
    {
        if (request.DelaySeconds == 0 && !request.SkipOversizedMessages)
        {
            return null;
        }

        return new SendOptions
        {
            ScheduledEnqueueTime = request.DelaySeconds > 0
                ? timeProvider.GetUtcNow().AddSeconds(request.DelaySeconds)
                : null,
            SkipOversizedMessages = request.SkipOversizedMessages
        };
    }
}

internal sealed record RequestReportsRequest(
    string Name,
    int Count,
    int DelaySeconds,
    IReadOnlyList<int>? OversizedPositions = null,
    bool SkipOversizedMessages = false
);
