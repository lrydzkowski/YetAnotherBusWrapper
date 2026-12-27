using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers queue 'orders' in the default namespace and queue 'reports' in namespace 'billing' with the same QueueName.
// Only 'orders' is created on startup, because both namespaces connect to one emulator.
// Expect: The host starts, both queues are logged with the same entity name, and queue 'orders' is created and then
// deleted when the host stops.
internal class T13SameQueueNameInDifferentNamespaces : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 13;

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
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("shared");
                        options.CreateOnStartup = false;
                        options.DeleteOnShutdown = false;
                    }
                );
            }
        );
    }
}
