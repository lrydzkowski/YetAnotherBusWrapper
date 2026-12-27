using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers two queues in the default namespace without entity names in the options. Their logical entity names differ
// only in a dot, which sanitizing removes. Both are created on startup.
// Expect: The sanitized name is logged as a warning, host start throws InvalidOperationException with the entity kind,
// both logical entity names, the shared entity name and the default namespace, and no entity is created.
internal class T09DefaultQueueNamesEqualAfterSanitizing : IEntityNameCollisionsTestCase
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
            scope.GetQueueName("orders.new"),
            queue => queue.Options.Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddQueue<ReportGenerated>(
            scope.GetQueueName("ordersnew"),
            queue => queue.Options.Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
