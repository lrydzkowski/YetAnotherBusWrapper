using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue, a topic, and a subscription without entity names in the options. Their logical entity names
// contain uppercase letters, underscores, a dot, and a slash. Sends and consumes one order through the queue and the
// topic.
// Expect: The unsupported characters are removed and the names are lowercased, with one warning per entity, and both
// orders are delivered.
internal class T03InvalidCharacters : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 3;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            scope.GetQueueName("Orders_v1.new"),
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("Order_Events"),
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "Audit/All_Orders",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                        }
                    )
                );
            }
        );
    }

    public IReadOnlyList<DefaultEntityNamesOrder> GetConsumedOrders(TestCaseScope scope)
    {
        return
        [
            new DefaultEntityNamesOrder(
                scope.GetQueueName("Orders_v1.new"),
                new OrderPlaced("order-001", 1, OrderStatus.New)
            ),
            new DefaultEntityNamesOrder(
                scope.GetTopicName("Order_Events"),
                new OrderPlaced("order-002", 2, OrderStatus.New)
            )
        ];
    }
}
