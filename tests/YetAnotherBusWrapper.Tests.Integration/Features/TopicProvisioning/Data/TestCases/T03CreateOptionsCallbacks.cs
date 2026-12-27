using Azure.Messaging.ServiceBus.Administration;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic and subscriptions with create options callbacks that set AutoDeleteOnIdle to 10 minutes for the
// topic, and 15 minutes plus a 45 second LockDuration for the subscriptions.
// Expect: the recorded create options contain these values, and both created subscriptions have a 45 second lock
// duration.
internal class T03CreateOptionsCallbacks : ITopicProvisioningTestCase
{
    public int TestCaseId => 3;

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
    }

    public void ConfigureTopicCreateOptions(CreateTopicOptions options)
    {
        options.AutoDeleteOnIdle = TimeSpan.FromMinutes(10);
    }

    public void ConfigureSubscriptionCreateOptions(CreateSubscriptionOptions options)
    {
        options.AutoDeleteOnIdle = TimeSpan.FromMinutes(15);
        options.LockDuration = TimeSpan.FromSeconds(45);
    }
}
