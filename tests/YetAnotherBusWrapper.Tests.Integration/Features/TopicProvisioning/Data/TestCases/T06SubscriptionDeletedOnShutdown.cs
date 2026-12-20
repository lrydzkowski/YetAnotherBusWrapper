using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic and both subscriptions on startup with DeleteOnShutdown enabled only for the shipping subscription.
// Expect: on stop only the shipping subscription is deleted, and the topic and billing subscription remain.
internal class T06SubscriptionDeletedOnShutdown : ITopicProvisioningTestCase
{
    public int TestCaseId => 6;

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.DeleteOnShutdown = subscriptionLogicalName == "shipping";
    }
}
