using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

// Stops the host with a 1 second ConsumerStopTimeout while the billing consumer is busy for 30 seconds and ignores
// cancellation. The host shutdown timeout is 30 seconds. Both subscriptions use DeleteOnShutdown.
// Expect: stopping the host throws a TimeoutException, a warning names 'orders/billing', both subscriptions are
// deleted, and the host is disposed while the billing consumer is still busy.
internal class T04ConsumerStopTimeoutElapsed : IShutdownTestCase
{
    public int TestCaseId => 4;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public OrderPlaced Message => new("order-1", 1, OrderStatus.New);

    public TimeSpan ConsumerBusyDuration => TimeSpan.FromSeconds(30);

    public bool ConsumerObservesCancellation => false;

    public TimeSpan StopTimeout => TimeSpan.FromSeconds(30);

    public bool HoldDeletions => false;

    public void ConfigureShutdown(ShutdownOptions options)
    {
        options.ConsumerStopTimeout = TimeSpan.FromSeconds(1);
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }
}
