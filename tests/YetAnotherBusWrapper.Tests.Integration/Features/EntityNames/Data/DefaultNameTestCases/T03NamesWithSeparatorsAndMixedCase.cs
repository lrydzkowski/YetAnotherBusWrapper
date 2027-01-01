using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue, a topic, and a subscription without entity names in the options. Their logical entity names
// contain uppercase letters, underscores, periods, and, for the queue and the topic, slashes. Sends and consumes one
// order through the queue and the topic.
// Expect: The entities are created and logged under their logical entity names, unchanged and without warnings, and
// both orders are delivered. The emulator lists queue and topic names in lowercase.
internal class T03NamesWithSeparatorsAndMixedCase : IDefaultEntityNamesTestCase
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
            scope.GetQueueName("Orders_v1.new/eu"),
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
            scope.GetTopicName("Order_Events/eu"),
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
                    "Audit_All.Orders",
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
                scope.GetQueueName("Orders_v1.new/eu"),
                new OrderPlaced("order-001", 1, OrderStatus.New)
            ),
            new DefaultEntityNamesOrder(
                scope.GetTopicName("Order_Events/eu"),
                new OrderPlaced("order-002", 2, OrderStatus.New)
            )
        ];
    }
}
