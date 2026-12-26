using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Provisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace and leaves FailStartupOnProvisioningError unset. The create
// options callback of queue 'orders' throws.
// Expect: the host starts, the failure to create 'orders' is logged as an error, and no queue exists.
internal class T04FailureWithNamespaceSettingOff : INamespaceQueueDefaultsTestCase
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
                    options.CreateOnStartup = true;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
                queue.ConfigureCreateOptions(_ => throw new InvalidOperationException("Create options rejected."));
            }
        );
    }
}
