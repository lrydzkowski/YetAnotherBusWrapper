using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers a queue with a consumer, a topic with a subscription, and then the default namespace they use. All entities
// are created on startup and deleted on shutdown. Sends one order to the queue and one to the topic.
// Expect: the entities are created, both orders are consumed over one shared WebSocket, all entities are healthy, and
// they are deleted when the host stops.
internal class T01SeveralEntitiesInDefaultNamespace : INamespacesTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<string> ExistingQueues => [];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New), 1),
        new("order-events", new OrderPlaced("order-002", 2, OrderStatus.New), 1)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = context.Scope.GetQueueName("orders");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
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
                            options.DeleteOnShutdown = true;
                        }
                    )
                );
            }
        );
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = context.FirstWebSocketConnectionString;
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
    }

    public void ChangeSettingsAfterStart()
    {
    }
}
