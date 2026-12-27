using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers a queue and a topic with the same logical entity name in the default namespace, without entity names in the
// options. Both are created on startup.
// Expect: Host start throws InvalidOperationException with both logical entity names, the entity name and the default
// namespace, and no entity is created.
internal class T01DefaultNames : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 1;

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
            scope.GetQueueName("orders"),
            queue => queue.Options.Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddTopic<ReportGenerated>(
            scope.GetTopicName("orders"),
            topic => topic.Options.Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
