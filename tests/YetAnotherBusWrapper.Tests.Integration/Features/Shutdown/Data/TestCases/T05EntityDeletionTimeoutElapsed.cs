using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

// Stops the host with an EntityDeletionTimeout of one second while a relay holds every deletion request and never
// forwards it to the emulator. The billing consumer observes cancellation. Both subscriptions use DeleteOnShutdown.
// Expect: the host stops without an exception, the failed deletion of each subscription is logged as an error, and both
// subscriptions remain.
internal class T05EntityDeletionTimeoutElapsed : IShutdownTestCase
{
    public int TestCaseId => 5;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public OrderPlaced Message => new("order-1", 1, OrderStatus.New);

    public TimeSpan ConsumerBusyDuration => TimeSpan.FromSeconds(60);

    public bool ConsumerObservesCancellation => true;

    public TimeSpan StopTimeout => TimeSpan.FromSeconds(30);

    public bool HoldDeletions => true;

    public void ConfigureShutdown(ShutdownOptions options)
    {
        options.EntityDeletionTimeout = TimeSpan.FromSeconds(1);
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
