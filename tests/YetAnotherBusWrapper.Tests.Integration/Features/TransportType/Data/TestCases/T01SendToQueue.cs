using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers the default namespace with AmqpWebSockets on an endpoint that accepts only WebSockets and a queue that uses
// it, then sends one order.
// Expect: the send returns Sent over a WebSocket, and the queue holds one message.
internal class T01SendToQueue : ITransportTypeTestCase
{
    public int TestCaseId => 1;

    public string LogicalName => "orders";

    public string SubscriptionName => "billing";

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public OrderPlaced? SentMessage => new("order-001", 2, OrderStatus.New);

    public string? ExistingMessageBody => null;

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
        builder.AddQueue<OrderPlaced>(
            LogicalName,
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName(LogicalName))
        );
    }
}
