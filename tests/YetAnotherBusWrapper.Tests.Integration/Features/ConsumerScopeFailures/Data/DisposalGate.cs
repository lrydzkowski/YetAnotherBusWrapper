namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data;

public sealed class DisposalGate : IAsyncDisposable
{
    private readonly TaskCompletionSource _disposalStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _opened = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public async ValueTask DisposeAsync()
    {
        _disposalStarted.TrySetResult();
        await _opened.Task;
    }

    public Task WaitForDisposalAsync(TimeSpan timeout, CancellationToken cancellationToken)
    {
        return _disposalStarted.Task.WaitAsync(timeout, cancellationToken);
    }

    public void Open()
    {
        _opened.TrySetResult();
    }
}
