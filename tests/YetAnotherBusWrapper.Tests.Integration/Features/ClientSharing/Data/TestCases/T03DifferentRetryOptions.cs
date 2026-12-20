using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic on the same connection string where the topic sets MaxRetries to 5 and the queue keeps
// the default.
// Expect: host start throws InvalidOperationException saying client retry options differ between queue 'reports' and
// topic 'orders', which use the same connection string, and nothing is sent or delivered.
internal class T03DifferentRetryOptions : IClientSharingTestCase
{
    public int TestCaseId => 3;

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
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.ClientRetry.MaxRetries = 5;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
    }
}
