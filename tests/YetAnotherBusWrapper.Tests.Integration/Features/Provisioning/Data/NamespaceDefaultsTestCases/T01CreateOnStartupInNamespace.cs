using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace. Queue 'orders' leaves the option unset, and queue 'invoices'
// turns it off.
// Expect: only 'orders' is created, and it remains after the host stops.
internal class T01CreateOnStartupInNamespace : INamespaceQueueDefaultsTestCase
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
                    options.CreateOnStartup = true;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
            }
        );
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("invoices");
                        options.CreateOnStartup = false;
                    }
                );
            }
        );
    }
}
