using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic on startup with DeleteOnShutdown while the subscription create options callback throws and
// FailStartupOnProvisioningError is enabled.
// Expect: StartAsync throws InvalidOperationException 'Create options rejected.', the subscription failure is logged as
// an error, and the created topic is deleted so no topics remain.
internal class T10ProvisioningFailureRollsBackCreatedEntities : ITopicProvisioningTestCase
{
    public int TestCaseId => 10;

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
