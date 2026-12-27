using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic and both subscriptions on startup with DeleteOnShutdown enabled only for the shipping subscription.
// Expect: on stop only the shipping subscription is deleted, and the topic and billing subscription remain.
internal class T06SubscriptionDeletedOnShutdown : ITopicProvisioningTestCase
{
    public int TestCaseId => 6;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionLogicalName => "billing";

    public string ShippingSubscriptionLogicalName => "shipping";

    public string InstanceName => "instance-01";

    public bool TopicExistsBeforeStart => false;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = subscriptionLogicalName == ShippingSubscriptionLogicalName;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
