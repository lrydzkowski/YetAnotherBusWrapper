using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Starts and stops the host with CreateOnStartup enabled for the topic and the billing and shipping subscriptions,
// using default options.
// Expect: the topic and both subscriptions are created with MaxDeliveryCount 10 and a 1 minute lock duration, creation
// is logged, and the entities remain after stop.
internal class T01CreateOnStartupWithDefaults : ITopicProvisioningTestCase
{
    public int TestCaseId => 1;

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
    }
}
