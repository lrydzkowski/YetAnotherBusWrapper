using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with the same namespace and the same credential instance, where only the topic sets
// MaxRetries to 5, and does not send messages.
// Expect: host start throws InvalidOperationException saying client retry options differ between queue 'reports' and
// topic 'orders', which use the same namespace and credential instance.
internal class T06DifferentRetryOptionsWithSharedCredential : IClientSharingTestCase
{
    private const string FullyQualifiedNamespace = "client-sharing.invalid";

    private readonly TokenCredential _credential = Substitute.For<TokenCredential>();

    public int TestCaseId => 6;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public IReadOnlyList<string> SubscriptionNames => [];

    public ReportGenerated? QueueMessage => null;

    public OrderPlaced? TopicMessage => null;

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = _credential;
        options.CreateOnStartup = false;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = _credential;
        options.CreateOnStartup = false;
        options.ClientRetry.MaxRetries = 5;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
