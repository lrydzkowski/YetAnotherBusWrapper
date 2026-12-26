using System.Collections.Concurrent;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;

public sealed class ScopeTracker
{
    private readonly ConcurrentQueue<ScopeEventDto> _events = new();
    private int _consumerInstanceCount;
    private int _dependencyInstanceCount;

    public int RegisterConsumerInstance()
    {
        return Interlocked.Increment(ref _consumerInstanceCount);
    }

    public int RegisterDependencyInstance()
    {
        return Interlocked.Increment(ref _dependencyInstanceCount);
    }

    public void Record(ScopeEventDto scopeEvent)
    {
        _events.Enqueue(scopeEvent);
    }

    public List<ScopeEventDto> GetEvents()
    {
        return _events.ToList();
    }

    public int GetConsumedCount()
    {
        return _events.Count(scopeEvent => scopeEvent.Kind == ScopeEventKind.Consumed);
    }
}
