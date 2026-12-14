using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

internal class T06DifferentRetryOptionsWithSharedCredential : IClientSharingTestCase
{
    private const string FullyQualifiedNamespace = "client-sharing.invalid";

    private readonly TokenCredential _credential = Substitute.For<TokenCredential>();

    public int TestCaseId => 6;

    public int SubscriptionCount => 0;

    public bool SendsMessages => false;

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
}
