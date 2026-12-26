using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data.TestCases;

// Disables only the billing subscription, then sends one report to the queue and one order to the topic.
// Expect: The queue, the topic and only the shipping subscription are provisioned, the billing consumer isn't started,
// both sends succeed, and the order is delivered to shipping but not to billing.
internal class T03DisabledSubscription : IDisabledEntitiesTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public ReportGenerated QueueMessage => new(1, "report-1");

    public OrderPlaced TopicMessage => new("order-001", 2, OrderStatus.New);

    public int ExpectedQueueDeliveries => 1;

    public int ExpectedBillingDeliveries => 0;

    public int ExpectedShippingDeliveries => 1;

    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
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
        if (subscriptionName != BillingSubscriptionName)
        {
            return;
        }

        options.Enabled = false;
        options.SubscriptionName = null;
    }
}
