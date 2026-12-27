using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers a queue and a topic with logical entity name 'orders' in the default namespace, with a different QueueName
// and TopicName. Both are created on startup.
// Expect: The host starts, and both entities are created and then deleted when the host stops.
internal class T05SharedLogicalNameWithDifferentEntityNames : IEntityNameCollisionsTestCase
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
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName("orders-queue");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddTopic<ReportGenerated>(
            "orders",
            topic => topic.Options.Configure(
                options =>
                {
                    options.TopicName = scope.GetTopicName("orders-topic");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
