using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue in the default namespace and a topic in namespace 'events'. The namespaces have different
// connection strings but the same administration connection string, only 'events' uses AmqpWebSockets, and no messages
// are sent.
// Expect: the host starts and stops without an exception because client options can differ between namespaces.
internal class T15DifferentTransportTypesWithSharedAdministrationConnectionString : INamespaceClientSharingTestCase
{
    public int TestCaseId => 15;

    public string QueueNamespaceName => NamespaceNames.Default;

    public string TopicNamespaceName => "events";

    public IReadOnlyList<string> SubscriptionNames => [];

    public ReportGenerated? QueueMessage => null;

    public OrderPlaced? TopicMessage => null;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddNamespace("events")
            .Configure(
                options =>
                {
                    options.ConnectionString =
                        "Endpoint=sb://other-namespace.servicebus.windows.net/;"
                        + "SharedAccessKeyName=name;SharedAccessKey=key";
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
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
