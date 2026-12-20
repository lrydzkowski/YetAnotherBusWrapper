using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic on startup while the subscription create options callback throws and FailStartupOnProvisioningError
// is enabled.
// Expect: StartAsync throws InvalidOperationException 'Create options rejected.', the failure to create
// 'orders/billing' is logged as an error, and the topic remains without subscriptions.
internal class T08SubscriptionProvisioningFailureFailsStartup : ITopicProvisioningTestCase
{
    public int TestCaseId => 8;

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
        options.FailStartupOnProvisioningError = true;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
        throw new InvalidOperationException("Create options rejected.");
    }
}
