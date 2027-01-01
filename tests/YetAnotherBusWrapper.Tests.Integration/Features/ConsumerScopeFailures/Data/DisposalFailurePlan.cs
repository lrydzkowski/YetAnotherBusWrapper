namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;

public sealed class DisposalFailurePlan
{
    private readonly int _failingDisposalCount;
    private int _disposalCount;

    public DisposalFailurePlan(int failingDisposalCount)
    {
        _failingDisposalCount = failingDisposalCount;
    }

    public void ThrowIfDisposalShouldFail()
    {
        int disposalNumber = Interlocked.Increment(ref _disposalCount);
        if (disposalNumber <= _failingDisposalCount)
        {
            throw new IOException($"Saving changes failed on disposal {disposalNumber}.");
        }
    }
}
