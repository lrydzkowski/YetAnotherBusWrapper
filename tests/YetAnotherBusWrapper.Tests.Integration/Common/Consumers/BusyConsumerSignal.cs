namespace YetAnotherBusWrapper.Tests.Integration.Common.Consumers;

public sealed class BusyConsumerSignal
{
    private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private volatile bool _isBusy;

    public BusyConsumerSignal(TimeSpan busyDuration, bool observesCancellation)
    {
        BusyDuration = busyDuration;
        ObservesCancellation = observesCancellation;
    }

    public TimeSpan BusyDuration { get; }

    public bool ObservesCancellation { get; }

    public bool IsBusy => _isBusy;

    public void MarkFinished()
    {
        _isBusy = false;
    }

    public void MarkStarted()
    {
        _isBusy = true;
        _started.TrySetResult();
    }

    public Task WaitUntilStartedAsync(TimeSpan timeout, CancellationToken cancellationToken)
    {
        return _started.Task.WaitAsync(timeout, cancellationToken);
    }
}
