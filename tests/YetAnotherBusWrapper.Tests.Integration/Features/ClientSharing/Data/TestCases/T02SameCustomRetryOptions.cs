using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with one subscription on the same connection string, both with the same custom client
// retry options, then sends one report and one order.
// Expect: the host starts with the custom retry options on both registrations, both sends return Sent, and the queue
// and the subscription each get one delivery.
internal class T02SameCustomRetryOptions : IClientSharingTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public IReadOnlyList<string> SubscriptionNames => ["subscription-01"];

    public ReportGenerated? QueueMessage => new(1, "report-1");

    public OrderPlaced? TopicMessage => new("order-001", 2, OrderStatus.New);

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
        options.ClientRetry.MaxRetries = 4;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(20);
        options.ClientRetry.MaxDelay = TimeSpan.FromSeconds(5);
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.ClientRetry.MaxRetries = 4;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(20);
        options.ClientRetry.MaxDelay = TimeSpan.FromSeconds(5);
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
    }
}
