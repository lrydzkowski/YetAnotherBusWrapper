using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Creates the topic with a 5 minute DuplicateDetectionWindow and the subscriptions with MaxDeliveryCount 3 (billing)
// and 7 (shipping).
// Expect: the topic requires duplicate detection with a 5 minute window, the subscriptions have MaxDeliveryCount 3 and
// 7, and the entities remain after stop.
internal class T02MaxDeliveryCountAndDuplicateDetection : ITopicProvisioningTestCase
{
    public int TestCaseId => 2;

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
        options.DuplicateDetectionWindow = TimeSpan.FromMinutes(5);
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.CreateOnStartup = true;
        options.MaxDeliveryCount = subscriptionLogicalName == "billing" ? 3 : 7;
    }
}
