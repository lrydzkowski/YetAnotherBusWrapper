using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue, a topic and ten subscriptions on the same connection string with default client retry options,
// then sends one report and one order.
// Expect: the host starts, both sends return Sent, the queue consumer gets one delivery and the ten subscriptions get
// ten deliveries, and the queue, topic and subscriptions are created.
internal class T01DefaultRetryOptionsWithManyRegistrations : IClientSharingTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public IReadOnlyList<string> SubscriptionNames =>
    [
        "subscription-01",
        "subscription-02",
        "subscription-03",
        "subscription-04",
        "subscription-05",
        "subscription-06",
        "subscription-07",
        "subscription-08",
        "subscription-09",
        "subscription-10"
    ];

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
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
    }
}
