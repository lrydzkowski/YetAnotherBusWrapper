using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers the default namespace with queue 'orders' and namespace 'billing' with topic 'order-events' for the same
// message type. Each namespace has its own WebSocket endpoint, and the queue and the subscription use the Peek health
// check. Sends one order to each entity.
// Expect: both orders are consumed, each endpoint accepts one WebSocket, all entities are healthy, and the topic is
// deleted when the host stops.
internal class T02OneMessageTypeInTwoNamespaces : INamespacesTestCase
{
    public int TestCaseId => 2;

    public IReadOnlyList<string> ExistingQueues => ["orders"];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New), 1),
        new("order-events", new OrderPlaced("order-002", 2, OrderStatus.New), 1)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.AddNamespace()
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
                    options.ConnectionString = context.SecondWebSocketConnectionString;
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = context.Scope.GetQueueName("orders");
                        options.HealthCheck = HealthCheckKind.Peek;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = context.Scope.GetTopicName("order-events");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "audit";
                            options.CreateOnStartup = true;
                            options.HealthCheck = HealthCheckKind.Peek;
                        }
                    )
                );
            }
        );
    }

    public void ChangeSettingsAfterStart()
    {
    }
}
