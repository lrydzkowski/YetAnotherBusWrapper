using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers a queue in the default namespace and a topic in namespace 'billing' with the same logical entity name and
// no entity names in the options. Only the queue is created on startup, because both namespaces connect to one
// emulator.
// Expect: The host starts, both entities are logged with the same entity name, and the queue is created and then
// deleted when the host stops.
internal class T04DifferentNamespaces : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 4;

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
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = false;
                    }
                );
            }
        );
    }
}
