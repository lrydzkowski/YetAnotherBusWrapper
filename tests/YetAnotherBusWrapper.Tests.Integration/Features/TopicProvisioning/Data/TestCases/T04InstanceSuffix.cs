using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic with UseInstanceSuffix and enables UseInstanceSuffix only for the billing subscription, with
// instance name instance-01.
// Expect: the topic is created as topic-provisioning-t004-orders-instance-01 with subscriptions billing-instance-01 and
// shipping, which keeps its name.
internal class T04InstanceSuffix : ITopicProvisioningTestCase
{
    public int TestCaseId => 4;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionLogicalName => "billing";

    public string ShippingSubscriptionLogicalName => "shipping";

    public string InstanceName => "instance-01";

    public bool TopicExistsBeforeStart => false;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.UseInstanceSuffix = true;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.UseInstanceSuffix = subscriptionLogicalName == BillingSubscriptionLogicalName;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
