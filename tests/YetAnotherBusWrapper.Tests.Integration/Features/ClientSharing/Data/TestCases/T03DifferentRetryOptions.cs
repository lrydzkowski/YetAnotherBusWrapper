using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic on the same connection string where the topic sets MaxRetries to 5 and the queue keeps
// the default.
// Expect: host start throws InvalidOperationException saying client retry options differ between queue 'reports' and
// topic 'orders', which use the same connection string, and nothing is sent or delivered.
internal class T03DifferentRetryOptions : IClientSharingTestCase
{
    public int TestCaseId => 3;

    public int SubscriptionCount => 1;

    public void ConfigureTopic(TopicOptions options)
    {
        options.ClientRetry.MaxRetries = 5;
    }
}
