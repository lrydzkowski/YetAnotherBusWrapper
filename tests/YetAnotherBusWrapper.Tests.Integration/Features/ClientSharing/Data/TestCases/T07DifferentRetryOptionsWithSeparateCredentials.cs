using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

internal class T07DifferentRetryOptionsWithSeparateCredentials : IClientSharingTestCase
{
    private const string FullyQualifiedNamespace = "client-sharing.invalid";

    public int TestCaseId => 7;

    public int SubscriptionCount => 0;

    public bool SendsMessages => false;

    public void ConfigureQueue(QueueOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = Substitute.For<TokenCredential>();
        options.CreateOnStartup = false;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = Substitute.For<TokenCredential>();
        options.CreateOnStartup = false;
        options.ClientRetry.MaxRetries = 5;
    }
}
