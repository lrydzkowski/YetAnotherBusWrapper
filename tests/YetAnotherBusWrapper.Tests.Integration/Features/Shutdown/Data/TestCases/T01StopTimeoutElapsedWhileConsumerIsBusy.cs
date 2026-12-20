namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

// Stops the host with a 1 second timeout while the billing consumer is busy for 5 seconds and ignores cancellation.
// Both subscriptions use DeleteOnShutdown.
// Expect: the host stops without an exception, and the billing and shipping subscriptions are deleted and logged as
// deleted.
internal class T01StopTimeoutElapsedWhileConsumerIsBusy : IShutdownTestCase
{
    public int TestCaseId => 1;

    public TimeSpan ConsumerBusyDuration => TimeSpan.FromSeconds(5);

    public bool ConsumerObservesCancellation => false;

    public TimeSpan StopTimeout => TimeSpan.FromSeconds(1);
}
