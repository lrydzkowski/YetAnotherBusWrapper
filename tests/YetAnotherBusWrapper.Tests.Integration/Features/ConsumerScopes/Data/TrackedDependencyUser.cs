namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data;

public sealed class TrackedDependencyUser
{
    public TrackedDependencyUser(TrackedDependency dependency)
    {
        Dependency = dependency;
    }

    public TrackedDependency Dependency { get; }
}
