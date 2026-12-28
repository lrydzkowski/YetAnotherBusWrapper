using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

// Stops the host with a 1 second timeout while the billing consumer is busy for 5 seconds and ignores cancellation.
// Both subscriptions use DeleteOnShutdown.
// Expect: the host stops without an exception, and the billing and shipping subscriptions are deleted and logged as
// deleted.
internal class T01StopTimeoutElapsedWhileConsumerIsBusy : IShutdownTestCase
{
    public int TestCaseId => 1;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public OrderPlaced Message => new("order-1", 1, OrderStatus.New);

    public TimeSpan ConsumerBusyDuration => TimeSpan.FromSeconds(5);

    public bool ConsumerObservesCancellation => false;

    public TimeSpan StopTimeout => TimeSpan.FromSeconds(1);

    public bool HoldDeletions => false;

    public void ConfigureShutdown(ShutdownOptions options)
    {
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
