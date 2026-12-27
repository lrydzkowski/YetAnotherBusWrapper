using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers queues 'orders' and 'reports' in the default namespace. Their QueueName values differ only in case. Both
// are created on startup.
// Expect: Host start throws InvalidOperationException with the entity kind, both logical entity names, the shared
// entity name and the default namespace, and no entity is created.
internal class T08ExplicitQueueNames : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 8;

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
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName("shared");
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
