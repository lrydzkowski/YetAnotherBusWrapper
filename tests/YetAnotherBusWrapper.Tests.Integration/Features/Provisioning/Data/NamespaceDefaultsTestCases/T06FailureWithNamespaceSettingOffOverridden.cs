using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace. Queue 'orders' turns on FailStartupOnProvisioningError, and its
// create options callback throws.
// Expect: StartAsync throws InvalidOperationException 'Create options rejected.', the failure to create 'orders' is
// logged as an error, and no queue exists.
internal class T06FailureWithNamespaceSettingOffOverridden : INamespaceQueueDefaultsTestCase
{
    public int TestCaseId => 6;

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
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.FailStartupOnProvisioningError = true;
                    }
                );
                queue.ConfigureCreateOptions(_ => throw new InvalidOperationException("Create options rejected."));
            }
        );
    }
}
