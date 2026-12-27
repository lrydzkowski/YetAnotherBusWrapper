using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers queue 'orders' and topic 'order-events' in namespace 'billing' with the same QueueName and TopicName. Both
// are created on startup.
// Expect: Host start throws InvalidOperationException with both logical entity names, the shared entity name and
// namespace 'billing', and no entity is created.
internal class T03ExplicitNamesInNamedNamespace : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 3;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("shared");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
            }
        );
        builder.AddTopic<ReportGenerated>(
            "order-events",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("shared");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
            }
        );
    }
}
