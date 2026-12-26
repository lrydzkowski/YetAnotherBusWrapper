using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for the default namespace. Queue 'orders' turns the
// second option off, and its create options callback throws.
// Expect: the host starts, the failure to create 'orders' is logged as an error, and no queue exists.
internal class T05FailureWithNamespaceSettingOnOverridden : INamespaceQueueDefaultsTestCase
{
    public int TestCaseId => 5;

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
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.FailStartupOnProvisioningError = false;
                    }
                );
                queue.ConfigureCreateOptions(_ => throw new InvalidOperationException("Create options rejected."));
            }
        );
    }
}
