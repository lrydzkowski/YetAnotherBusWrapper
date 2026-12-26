using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

// Leaves CreateOnStartup unset for the default namespace. Queue 'orders' turns the option on, and queue 'invoices'
// leaves it unset.
// Expect: only 'orders' is created, and it remains after the host stops.
internal class T02CreateOnStartupOnQueue : INamespaceQueueDefaultsTestCase
{
    public int TestCaseId => 2;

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
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.CreateOnStartup = true;
                    }
                );
            }
        );
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("invoices"));
            }
        );
    }
}
