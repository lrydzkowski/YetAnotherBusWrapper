using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.TestCases;

// Sets each subscription name to its logical name followed by a hyphen and 60 'a' characters, then creates the
// subscriptions on startup.
// Expect: a warning is logged for each name longer than 50 characters, and the subscriptions are created with names cut
// to 50 characters.
internal class T09SubscriptionNameLongerThanLimit : ITopicProvisioningTestCase
{
    public int TestCaseId => 9;

    public void ConfigureTopic(TopicOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void ConfigureSubscription(string subscriptionLogicalName, SubscriptionOptions options)
    {
        options.SubscriptionName = $"{subscriptionLogicalName}-{new string('a', 60)}";
        options.CreateOnStartup = true;
    }
}
