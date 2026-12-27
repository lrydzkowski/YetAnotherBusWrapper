using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers queue 'orders' and topic 'order-events' in the default namespace. QueueName and TopicName differ only in
// case. Both are created on startup.
// Expect: Host start throws InvalidOperationException with both logical entity names, the shared entity name and the
// default namespace, and no entity is created.
internal class T02ExplicitNames : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 2;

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
                    options.QueueName = scope.GetQueueName("Shared");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddTopic<ReportGenerated>(
            "order-events",
            topic => topic.Options.Configure(
                options =>
                {
                    options.TopicName = scope.GetTopicName("shared");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
