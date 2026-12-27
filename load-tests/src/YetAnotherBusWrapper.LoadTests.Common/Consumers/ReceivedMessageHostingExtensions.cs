using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace YetAnotherBusWrapper.LoadTests.Common.Consumers;

public static class ReceivedMessageHostingExtensions
{
    public static IHostApplicationBuilder AddReceivedMessageRecorder(this IHostApplicationBuilder builder)
    {
        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ReceivedMessageRecorder>();

        return builder;
    }

    public static IEndpointRouteBuilder MapReceivedMessageCountEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(
            "/messages/count",
            (ReceivedMessageRecorder recorder) => TypedResults.Ok(new ReceivedMessageCountResponse(recorder.Count))
        );

        return endpoints;
    }
}
