using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue in the default namespace and a topic in namespace 'events'. Both namespaces have the same
// connection string, only 'events' uses AmqpWebSockets and sets MaxRetries to 5, and no messages are sent.
// Expect: the host starts and stops without an exception because client options can differ between namespaces.
internal class T16SameConnectionStringWithDifferentClientOptions : INamespaceClientSharingTestCase
{
    public int TestCaseId => 16;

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
                    scope.ConfigureNamespace(options);
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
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
