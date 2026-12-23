using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers a queue with AmqpWebSockets on an endpoint that accepts only WebSockets, then sends one order.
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
        builder.AddQueue<OrderPlaced>(LogicalName)
            .Configure(
                options =>
                {
                    options.ConnectionString = webSocketConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.QueueName = scope.GetQueueName(LogicalName);
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
    }
}
