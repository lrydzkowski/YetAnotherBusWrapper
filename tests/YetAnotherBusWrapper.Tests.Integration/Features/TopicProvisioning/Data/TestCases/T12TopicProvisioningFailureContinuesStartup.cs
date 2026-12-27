using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic and subscriptions on startup while the topic create options callback throws and
// FailStartupOnProvisioningError is disabled.
// Expect: the host starts and stops without throwing, the failure to create topic 'orders' is logged as an error, both
// subscriptions fail to be created without the topic, and no topic exists.
internal class T12TopicProvisioningFailureContinuesStartup : ITopicProvisioningTestCase
{
    public int TestCaseId => 12;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionLogicalName => "billing";

    public string ShippingSubscriptionLogicalName => "shipping";

    public string InstanceName => "instance-01";

    public bool TopicExistsBeforeStart => false;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = false;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = false;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
        throw new InvalidOperationException("Create options rejected.");
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
