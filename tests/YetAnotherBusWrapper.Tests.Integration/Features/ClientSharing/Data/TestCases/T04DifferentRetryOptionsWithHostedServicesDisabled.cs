using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic on the same connection string with different client retry options and disables hosted
// services, then sends one report and one order.
// Expect: the host starts, but both SendAsync calls throw InvalidOperationException about the different client retry
// options, and nothing is delivered.
internal class T04DifferentRetryOptionsWithHostedServicesDisabled : IClientSharingTestCase
{
    public int TestCaseId => 4;

    public int SubscriptionCount => 1;

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
        builder.DisableHostedServices();
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.ClientRetry.MaxRetries = 5;
    }
}
