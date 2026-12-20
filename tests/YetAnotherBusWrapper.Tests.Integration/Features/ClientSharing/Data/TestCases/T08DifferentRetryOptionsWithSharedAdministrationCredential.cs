using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with separate credentials but the same namespace and administration credential
// instance, where only the topic sets MaxRetries to 5.
// Expect: host start throws InvalidOperationException saying client retry options differ between queue 'reports' and
// topic 'orders', which use the same administration namespace and credential instance.
internal class T08DifferentRetryOptionsWithSharedAdministrationCredential : IClientSharingTestCase
{
    private const string FullyQualifiedNamespace = "client-sharing.invalid";

    private readonly TokenCredential _administrationCredential = Substitute.For<TokenCredential>();

    public int TestCaseId => 8;

    public int SubscriptionCount => 0;

    public bool SendsMessages => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = Substitute.For<TokenCredential>();
        options.AdministrationCredential = _administrationCredential;
        options.CreateOnStartup = false;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = Substitute.For<TokenCredential>();
        options.AdministrationCredential = _administrationCredential;
        options.CreateOnStartup = false;
        options.ClientRetry.MaxRetries = 5;
    }
}
