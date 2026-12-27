using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for the default namespace. Both queues use namespace
// 'own', which leaves both options off. Queue 'orders' leaves both options unset. Queue 'invoices' turns on
// CreateOnStartup, and its create options callback throws.
// Expect: the host starts, 'orders' isn't created, the failure to create 'invoices' is logged as an error, and no queue
// exists.
internal class T08OwnNamespace : INamespaceQueueDefaultsTestCase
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
                    options.CreateOnStartup = true;
                    options.FailStartupOnProvisioningError = true;
                }
            );
        builder.AddNamespace("own")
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
                queue.UseNamespace("own");
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
            }
        );
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("own");
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("invoices");
                        options.CreateOnStartup = true;
                    }
                );
                queue.ConfigureCreateOptions(_ => throw new InvalidOperationException("Create options rejected."));
            }
        );
    }
}
