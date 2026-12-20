using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with different connection strings but the same administration connection string, where
// only the topic sets MaxRetries to 5.
// Expect: host start throws InvalidOperationException saying client retry options differ between queue 'reports' and
// topic 'orders', which use the same administration connection string.
internal class T05DifferentRetryOptionsWithSharedAdministrationConnectionString : IClientSharingTestCase
{
    public int TestCaseId => 5;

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
        options.ConnectionString =
            "Endpoint=sb://other-namespace.servicebus.windows.net/;SharedAccessKeyName=name;SharedAccessKey=key";
        options.ClientRetry.MaxRetries = 5;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
    }
}
