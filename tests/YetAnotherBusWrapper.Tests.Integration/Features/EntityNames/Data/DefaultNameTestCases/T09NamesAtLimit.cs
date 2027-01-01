using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue, a topic, and two subscriptions without entity names in the options. The queue and topic names have
// 260 characters including the 19 character test prefix, and the subscription names have 1 and 50 characters. Sends and
// consumes one order through the queue.
// Expect: The entities are created with these names without warnings, and the order is delivered.
internal class T09NamesAtLimit : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 9;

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
            scope.GetQueueName(new string('a', 241)),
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
            scope.GetTopicName(new string('b', 241)),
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
                    "c",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                        }
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    new string('d', 50),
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
                scope.GetQueueName(new string('a', 241)),
                new OrderPlaced("order-001", 1, OrderStatus.New)
            )
        ];
    }
}
