using Azure.Core;
using Azure.Messaging.ServiceBus;
using NSubstitute;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue in the default namespace and a topic in namespace 'events'. Both namespaces have separate
// credentials but the same host name and administration credential instance, and only 'events' uses AmqpWebSockets.
// Expect: the host starts and stops without an exception because client options can differ between namespaces.
internal class T12DifferentTransportTypesWithSharedAdministrationCredential : INamespaceClientSharingTestCase
{
    private readonly TokenCredential _administrationCredential = Substitute.For<TokenCredential>();

    public int TestCaseId => 12;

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
                    options.AdministrationCredential = _administrationCredential;
                }
            );
        builder.AddNamespace("events")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "client-sharing.invalid";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.AdministrationCredential = _administrationCredential;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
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
