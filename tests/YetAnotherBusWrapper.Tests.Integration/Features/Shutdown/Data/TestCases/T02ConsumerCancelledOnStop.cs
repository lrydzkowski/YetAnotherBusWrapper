using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data.TestCases;

// Stops the host while the billing consumer is busy for 60 seconds and observes cancellation. Both subscriptions use
// DeleteOnShutdown.
// Expect: the dispatcher logs that BusyConsumer was cancelled while handling the message from 'orders/billing', the
// host stops without an exception, and both subscriptions are deleted.
internal class T02ConsumerCancelledOnStop : IShutdownTestCase
{
    public int TestCaseId => 2;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public OrderPlaced Message => new("order-1", 1, OrderStatus.New);

    public TimeSpan ConsumerBusyDuration => TimeSpan.FromSeconds(60);

    public bool ConsumerObservesCancellation => true;

    public TimeSpan StopTimeout => TimeSpan.FromSeconds(30);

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
