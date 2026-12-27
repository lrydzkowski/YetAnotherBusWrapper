using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Pre-creates the topic and both subscriptions with MaxDeliveryCount 3, then starts the host with CreateOnStartup, a 5
// minute DuplicateDetectionWindow, and MaxDeliveryCount 5.
// Expect: no create options are built, each entity is logged as already existing, and the subscriptions keep
// MaxDeliveryCount 3.
internal class T07ExistingEntitiesLeftUnchanged : ITopicProvisioningTestCase
{
    public int TestCaseId => 7;

    public string TopicLogicalName => "orders";

    public string BillingSubscriptionLogicalName => "billing";

    public string ShippingSubscriptionLogicalName => "shipping";

    public string InstanceName => "instance-01";

    public bool TopicExistsBeforeStart => true;

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [new("billing", 3), new("shipping", 3)];

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.DuplicateDetectionWindow = TimeSpan.FromMinutes(5);
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.MaxDeliveryCount = 5;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
