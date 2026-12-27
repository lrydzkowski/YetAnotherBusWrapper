using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue in the default namespace and a disabled topic in namespace 'events'. Both namespaces have the same
// connection string, and only 'events' uses AmqpWebSockets.
// Expect: the host starts and stops without an exception, and only the queue is logged because the topic is disabled.
internal class T13DifferentTransportTypeOfDisabledTopic : INamespaceClientSharingTestCase
{
    public int TestCaseId => 13;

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
                topic.Options.Configure(
                    options =>
                    {
                        options.Enabled = false;
                        options.TopicName = scope.GetTopicName("orders");
                    }
                );
            }
        );
    }
}
