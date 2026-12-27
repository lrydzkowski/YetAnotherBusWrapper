using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue, a topic, and a subscription without entity names in the options. Their logical entity names are
// longer than the limits. Sends and consumes one order through the queue and the topic.
// Expect: The queue and topic names are cut to 260 characters and the subscription name to 50, with one warning per
// entity, and both orders are delivered.
internal class T04NamesLongerThanLimit : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 4;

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
            scope.GetQueueName(new string('a', 260)),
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
            scope.GetTopicName(new string('b', 260)),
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
                    new string('c', 60),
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
                scope.GetQueueName(new string('a', 260)),
                new OrderPlaced("order-001", 1, OrderStatus.New)
            ),
            new DefaultEntityNamesOrder(
                scope.GetTopicName(new string('b', 260)),
                new OrderPlaced("order-002", 2, OrderStatus.New)
            )
        ];
    }
}
