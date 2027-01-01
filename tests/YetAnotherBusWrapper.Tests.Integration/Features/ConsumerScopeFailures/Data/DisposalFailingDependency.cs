namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;

public sealed class DisposalFailingDependency : IDisposable
{
    private readonly DisposalFailurePlan _failurePlan;

    public DisposalFailingDependency(DisposalFailurePlan failurePlan)
    {
        _failurePlan = failurePlan;
    }

    public void Dispose()
    {
        _failurePlan.ThrowIfDisposalShouldFail();
    }
}
