using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers enabled queue 'orders' and disabled queue 'reports' in the default namespace with the same QueueName. Both
// are set to be created on startup.
// Expect: The host starts, and only queue 'orders' is logged, created, and then deleted when the host stops.
internal class T12DisabledDuplicateQueue : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 12;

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
                    options.QueueName = scope.GetQueueName("shared");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue => queue.Options.Configure(
                options =>
                {
                    options.Enabled = false;
                    options.QueueName = scope.GetQueueName("shared");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
