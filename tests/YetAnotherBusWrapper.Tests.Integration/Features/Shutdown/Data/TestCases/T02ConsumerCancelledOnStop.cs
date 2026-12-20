namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

// Stops the host while the billing consumer is busy for 60 seconds and observes cancellation. Both subscriptions use
// DeleteOnShutdown.
// Expect: the dispatcher logs that BusyConsumer was cancelled while handling the message from 'orders/billing', the
// host stops without an exception, and both subscriptions are deleted.
internal class T02ConsumerCancelledOnStop : IShutdownTestCase
{
    public int TestCaseId => 2;

    public TimeSpan ConsumerBusyDuration => TimeSpan.FromSeconds(60);

    public bool ConsumerObservesCancellation => true;

    public TimeSpan StopTimeout => TimeSpan.FromSeconds(30);
}
