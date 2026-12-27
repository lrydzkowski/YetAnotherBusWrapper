using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers an enabled queue and a disabled topic with the same logical entity name in the default namespace. Both are
// set to be created on startup.
// Expect: The host starts, and only the queue is logged, created, and then deleted when the host stops.
internal class T07DisabledTopic : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 7;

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
                    options.Enabled = false;
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
