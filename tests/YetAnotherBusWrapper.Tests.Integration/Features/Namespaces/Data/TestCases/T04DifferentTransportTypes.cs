using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers the default namespace with AMQP over TCP and namespace 'web-sockets' with AMQP over WebSockets, each with a
// queue and its consumer, and sends one order to each queue.
// Expect: both orders are consumed, and only namespace 'web-sockets' opens a WebSocket.
internal class T04DifferentTransportTypes : INamespacesTestCase
{
    public int TestCaseId => 4;

    public IReadOnlyList<string> ExistingQueues => ["orders", "invoices"];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New), 1),
        new("invoices", new OrderPlaced("order-002", 2, OrderStatus.New), 1)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = context.Scope.ConnectionString;
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                }
            );
        builder.AddNamespace("web-sockets")
            .Configure(
                options =>
                {
                    options.ConnectionString = context.FirstWebSocketConnectionString;
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options => options.QueueName = context.Scope.GetQueueName("orders")
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("web-sockets");
                queue.Options.Configure(
                    options => options.QueueName = context.Scope.GetQueueName("invoices")
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
    }

    public void ChangeSettingsAfterStart()
    {
    }
}
