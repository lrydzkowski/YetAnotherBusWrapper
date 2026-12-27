using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers the default namespace with AmqpWebSockets on an endpoint that accepts only WebSockets and a topic with a
// subscription that uses it. The subscription already holds one order.
// Expect: the consumer gets the order over a WebSocket, and the subscription is empty.
internal class T04ReceiveFromSubscription : ITransportTypeTestCase
{
    public int TestCaseId => 4;

    public string LogicalName => "orders";

    public string SubscriptionName => "billing";

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public OrderPlaced? SentMessage => null;

    public string? ExistingMessageBody => """{"orderId":"order-001","quantity":2,"status":"New"}""";

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, string webSocketConnectionString)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = webSocketConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
        builder.AddTopic<OrderPlaced>(
            LogicalName,
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName(LogicalName));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    SubscriptionName,
                    subscription => subscription.Options.Configure(
                        options => options.SubscriptionName = SubscriptionName
                    )
                );
            }
        );
    }
}
