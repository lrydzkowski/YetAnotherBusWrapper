using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers the default namespace with AmqpWebSockets on an endpoint that accepts only WebSockets and a queue with a
// Peek health check that uses it.
// Expect: the health check of the queue reports Healthy over a WebSocket.
internal class T05PeekQueue : ITransportTypeTestCase
{
    public int TestCaseId => 5;

    public string LogicalName => "orders";

    public string SubscriptionName => "billing";

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public OrderPlaced? SentMessage => null;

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
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName(LogicalName);
                    options.HealthCheck = HealthCheckKind.Peek;
                }
            )
        );
    }
}
