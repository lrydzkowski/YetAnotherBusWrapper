using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with different connection strings but the same administration connection string, where
// only the topic sets MaxRetries to 5.
// Expect: host start throws InvalidOperationException saying client retry options differ between queue 'reports' and
// topic 'orders', which use the same administration connection string.
internal class T05DifferentRetryOptionsWithSharedAdministrationConnectionString : IClientSharingTestCase
{
    public int TestCaseId => 5;

    public int SubscriptionCount => 1;

    public void ConfigureTopic(TopicOptions options)
    {
        options.ConnectionString =
            "Endpoint=sb://other-namespace.servicebus.windows.net/;SharedAccessKeyName=name;SharedAccessKey=key";
        options.ClientRetry.MaxRetries = 5;
    }
}
