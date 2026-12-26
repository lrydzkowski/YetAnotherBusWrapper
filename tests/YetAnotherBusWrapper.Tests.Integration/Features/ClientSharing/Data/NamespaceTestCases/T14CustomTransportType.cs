using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue and a topic in the default namespace, which uses AmqpWebSockets, and does not send messages.
// Expect: the host starts and stops without an exception.
internal class T14CustomTransportType : INamespaceClientSharingTestCase
{
    public int TestCaseId => 14;

    public string QueueNamespaceName => NamespaceNames.Default;

    public string TopicNamespaceName => NamespaceNames.Default;

    public IReadOnlyList<string> SubscriptionNames => [];

    public ReportGenerated? QueueMessage => null;

    public OrderPlaced? TopicMessage => null;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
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
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"))
        );
    }
}
