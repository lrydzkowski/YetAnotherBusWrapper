using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace YetAnotherBusWrapper.LoadTests.Common.Diagnostics;

public static class OperationalEndpoints
{
    public static IEndpointRouteBuilder MapOperationalEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => TypedResults.NoContent());
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        endpoints.MapHealthChecks("/health/ready");
        endpoints.MapPost(
            "/diagnostics/gc",
            () => TypedResults.Ok(GarbageCollectionDiagnostics.CollectAndReport())
        );

        return endpoints;
    }
}
