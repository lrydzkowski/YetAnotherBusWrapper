using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers two queues in the default namespace without entity names in the options. Their logical entity names differ
// only in a period. Both are created on startup.
// Expect: The host starts without a warning, and both queues are created under their logical entity names.
internal class T09DefaultQueueNamesDifferingInPeriod : IEntityNameCollisionsTestCase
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
