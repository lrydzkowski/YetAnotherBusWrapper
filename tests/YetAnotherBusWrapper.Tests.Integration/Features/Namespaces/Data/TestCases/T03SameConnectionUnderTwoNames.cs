using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers namespaces 'orders' and 'billing' with the same connection string and different client retry options, each
// with a queue and its consumer, and sends one order to each queue.
// Expect: both orders are consumed, and the endpoint accepts two WebSockets, one for each namespace.
internal class T03SameConnectionUnderTwoNames : INamespacesTestCase
{
    public int TestCaseId => 3;

    public IReadOnlyList<string> ExistingQueues => ["orders", "invoices"];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New), 1),
        new("invoices", new OrderPlaced("order-002", 2, OrderStatus.New), 1)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.AddNamespace("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = context.FirstWebSocketConnectionString;
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.ConnectionString = context.FirstWebSocketConnectionString;
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                    options.ClientRetry.MaxRetries = 5;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.UseNamespace("orders");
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
                queue.UseNamespace("billing");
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
