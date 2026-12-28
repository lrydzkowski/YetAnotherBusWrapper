using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Shutdown.Data;

public interface IShutdownTestCase
{
    int TestCaseId { get; }
    string TopicLogicalName { get; }
    string BillingSubscriptionName { get; }
    string ShippingSubscriptionName { get; }
    OrderPlaced Message { get; }
    TimeSpan ConsumerBusyDuration { get; }
    bool ConsumerObservesCancellation { get; }
    TimeSpan StopTimeout { get; }
    bool HoldDeletions { get; }
    void ConfigureShutdown(ShutdownOptions options);
    void ConfigureTopic(TopicOptions options);
    void ConfigureSubscription(string subscriptionName, SubscriptionOptions options);
}
