using System.Diagnostics.CodeAnalysis;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data;

[SuppressMessage(
    "Naming",
    "CA1711:Identifiers should not have incorrect suffix",
    Justification = "The type describes a Service Bus queue, not a collection."
)]
public record ExistingQueue(string LogicalName, bool RequiresSession);
