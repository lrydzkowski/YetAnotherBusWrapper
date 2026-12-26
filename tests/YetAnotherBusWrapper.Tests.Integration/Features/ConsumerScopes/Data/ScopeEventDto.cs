namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;

public record ScopeEventDto(
    ScopeEventKind Kind,
    string? OrderId,
    int? ConsumerInstance,
    int DependencyInstance,
    int? DependencyInstanceOfOtherService
);

public enum ScopeEventKind
{
    Consumed,
    DependencyDisposed
}
