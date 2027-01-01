using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Sets each subscription name to its logical name followed by a hyphen and 40 'a' characters, which fits in 50
// characters, and creates the subscriptions on startup with UseInstanceSuffix and instance name instance-01.
// Expect: a warning is logged for each name that is longer than 50 characters with the instance suffix, and the
// subscriptions are created with the configured part cut so that the names have 50 characters.
internal class T09SubscriptionNameLongerThanLimitWithInstanceSuffix : ITopicProvisioningTestCase
{
    public int TestCaseId => 9;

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
        options.SubscriptionName = $"{subscriptionLogicalName}-{new string('a', 40)}";
        options.CreateOnStartup = true;
        options.UseInstanceSuffix = true;
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
    }
}
