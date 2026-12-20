using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic and both subscriptions on startup with DeleteOnShutdown enabled for all of them.
// Expect: on stop both subscriptions and then the topic are deleted and logged as deleted, and no topics remain.
internal class T05DeleteOnShutdown : ITopicProvisioningTestCase
{
    public int TestCaseId => 5;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionLogicalName => "billing";

    public string ShippingSubscriptionLogicalName => "shipping";

    public string InstanceName => "instance-01";

    public bool TopicExistsBeforeStart => false;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = true;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
