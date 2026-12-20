using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data.TestCases;

// Disables the topic (empty connection string, no topic name, no subscription names) while the queue stays enabled,
// then sends one report to the queue and one order to the topic.
// Expect: The host starts, neither the topic nor its subscriptions are provisioned and both subscription consumers
// aren't started, the topic send throws InvalidOperationException "Can't send to topic 'orders' because it is
// disabled.", and the report is sent and delivered to the queue consumer.
internal class T02DisabledTopic : IDisabledEntitiesTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public ReportGenerated QueueMessage => new(1, "report-1");

    public OrderPlaced TopicMessage => new("order-001", 2, OrderStatus.New);

    public int ExpectedQueueDeliveries => 1;

    public int ExpectedBillingDeliveries => 0;

    public int ExpectedShippingDeliveries => 0;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.Enabled = false;
        options.ConnectionString = "";
        options.TopicName = null;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.SubscriptionName = null;
    }
}
