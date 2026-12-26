using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data;

internal record NamespacesHealthDto(string Name, HealthStatus Status, string? Description);
