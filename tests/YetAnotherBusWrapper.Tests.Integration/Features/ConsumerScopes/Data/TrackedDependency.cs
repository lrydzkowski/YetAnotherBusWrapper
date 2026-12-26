namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;

public sealed class TrackedDependency : IDisposable
{
    private readonly ScopeTracker _tracker;

    public TrackedDependency(ScopeTracker tracker)
    {
        _tracker = tracker;
        Instance = tracker.RegisterDependencyInstance();
    }

    public int Instance { get; }

    public void Dispose()
    {
        _tracker.Record(new ScopeEventDto(ScopeEventKind.DependencyDisposed, null, null, Instance, null));
    }
}
