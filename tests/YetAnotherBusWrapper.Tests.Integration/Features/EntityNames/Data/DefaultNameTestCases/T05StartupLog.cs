using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers entities in the default namespace and in namespace "billing", a queue and a topic with a subscription in
// namespace "own", a disabled queue, a disabled subscription, and a subscription of a disabled topic.
// Expect: Each enabled entity is logged once with its kind, logical entity name, entity name, and registered namespace.
// No connection string is logged, and disabled entities have no such message.
internal class T05StartupLog : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 5;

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
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddNamespace("own")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(scope.GetQueueName("default-queue"));
        builder.AddQueue<OrderPlaced>(scope.GetQueueName("billing-queue"), queue => queue.UseNamespace("billing"));
        builder.AddQueue<OrderPlaced>(scope.GetQueueName("own-queue"), queue => queue.UseNamespace("own"));
        builder.AddQueue<OrderPlaced>(
            scope.GetQueueName("disabled-queue"),
            queue => queue.Options.Configure(options => options.Enabled = false)
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("billing-topic"),
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(options => options.CreateOnStartup = true);
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription => subscription.Options.Configure(options => options.CreateOnStartup = true)
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "disabled",
                    subscription => subscription.Options.Configure(options => options.Enabled = false)
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("own-topic"),
            topic =>
            {
                topic.UseNamespace("own");
                topic.Options.Configure(options => options.CreateOnStartup = true);
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription => subscription.Options.Configure(options => options.CreateOnStartup = true)
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("disabled-topic"),
            topic =>
            {
                topic.Options.Configure(options => options.Enabled = false);
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("audit");
            }
        );
    }

    public IReadOnlyList<DefaultEntityNamesOrder> GetConsumedOrders(TestCaseScope scope)
    {
        return [];
    }
}
