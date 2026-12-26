using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue in the default namespace and a topic in namespace 'events'. Both namespaces have the same host name
// but separate credential instances, only 'events' sets MaxRetries to 5, and no messages are sent.
// Expect: the host starts and stops without an exception because client options can differ between namespaces.
internal class T07DifferentRetryOptionsWithSeparateCredentials : INamespaceClientSharingTestCase
{
    public int TestCaseId => 7;

    public string QueueNamespaceName => NamespaceNames.Default;

    public string TopicNamespaceName => "events";

    public IReadOnlyList<string> SubscriptionNames => [];

    public ReportGenerated? QueueMessage => null;

    public OrderPlaced? TopicMessage => null;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "client-sharing.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddNamespace("events")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "client-sharing.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.ClientRetry.MaxRetries = 5;
                }
            );
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("reports"))
        );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.UseNamespace("events");
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
            }
        );
    }
}
