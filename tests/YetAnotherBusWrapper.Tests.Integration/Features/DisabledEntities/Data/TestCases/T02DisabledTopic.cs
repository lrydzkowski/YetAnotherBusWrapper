using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.DisabledEntities.Data.TestCases;

// Disables the topic (empty connection string, no topic name, no subscription names) while the queue stays enabled,
// then sends one report to the queue and one order to the topic.
// Expect: The host starts, neither the topic nor its subscriptions are provisioned and both subscription consumers
// aren't started, the topic send throws InvalidOperationException "Can't send to topic 'orders' because it is
// disabled.", and the report is sent and delivered to the queue consumer.
internal class T02DisabledTopic : IDisabledEntitiesTestCase
{
    public int TestCaseId => 2;

    public int ExpectedQueueDeliveries => 1;

    public int ExpectedBillingDeliveries => 0;

    public int ExpectedShippingDeliveries => 0;

    public void ConfigureTopic(TopicOptions options)
    {
        options.Enabled = false;
        options.ConnectionString = "";
        options.TopicName = null;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.SubscriptionName = null;
    }
}
