using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue, a topic, and subscription "audit" without entity names in the options, with UseInstanceSuffix on
// and instance name "fixed-instance-01", then sends and consumes one order through the queue and the topic.
// Expect: Each entity is created and logged under its logical entity name followed by "-fixed-instance-01", and both
// orders are delivered.
internal class T02WithInstanceSuffix : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 2;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.UseInstanceNameProvider<FixedInstanceNameProvider>();
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            scope.GetQueueName("orders"),
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                        options.UseInstanceSuffix = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("order-events"),
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                        options.UseInstanceSuffix = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                            options.UseInstanceSuffix = true;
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
            new DefaultEntityNamesOrder(scope.GetQueueName("orders"), new OrderPlaced("order-001", 1, OrderStatus.New)),
            new DefaultEntityNamesOrder(
                scope.GetTopicName("order-events"),
                new OrderPlaced("order-002", 2, OrderStatus.New)
            )
        ];
    }
}
