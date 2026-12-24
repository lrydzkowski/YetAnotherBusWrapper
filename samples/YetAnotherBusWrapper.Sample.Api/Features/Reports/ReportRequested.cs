using System.Text.Json.Serialization;

namespace YetAnotherBusWrapper.Sample.Api.Features.Reports;

public sealed record ReportRequested(
    string ReportId,
    string Name,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Content = null
);
