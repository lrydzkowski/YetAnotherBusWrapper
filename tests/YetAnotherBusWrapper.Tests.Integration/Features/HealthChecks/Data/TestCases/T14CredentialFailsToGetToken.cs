using System.Diagnostics.CodeAnalysis;
using Azure.Core;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.HealthChecks.Data.TestCases;

// Configures the namespace of the queue with a host name and a credential that throws when a token is requested, and
// runs the health checks with the default check kind when no topic or subscription exists.
// Expect: The overall status is Unhealthy, the queue entry carries the exception from the credential, and the other
// entries report that their entity doesn't exist, without an exception.
internal class T14CredentialFailsToGetToken : IHealthChecksTestCase
{
    public int TestCaseId => 14;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public string TopicNamespaceName => "events";

    public string BillingSubscriptionName => "billing";

    public string ShippingSubscriptionName => "shipping";

    public IReadOnlyList<ExistingQueue> ExistingQueues => [];

    public IReadOnlyList<string> ExistingTopics => [];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public bool RegistersBus => true;

    public void ConfigureBus(YetAnotherBusWrapperBuilder builder)
    {
    }

    [SuppressMessage(
        "Reliability",
        "CA2012:Use ValueTasks correctly",
        Justification = "NSubstitute configures the returned ValueTask, so the call is not awaited."
    )]
    public void ConfigureQueueNamespace(NamespaceOptions options)
    {
        TokenCredential credential = Substitute.For<TokenCredential>();
        credential.GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException("The credential can't get a token."));
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = "health-checks.invalid";
        options.Credential = credential;
    }

    public void ConfigureTopicNamespace(NamespaceOptions options)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
    }

    public void ConfigureTopic(TopicOptions options)
    {
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
