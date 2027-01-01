using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data.TestCases;

// Cancels startup while the administration request for queue 'reports' has no answer yet.
// FailStartupOnProvisioningError is off.
// Expect: StartAsync throws an OperationCanceledException, no creation error is logged, and topic 'orders' is not
// requested.
internal class T03CancelledStartupWithFailureSettingOff : IAdministrationTimeoutsTestCase
{
    public int TestCaseId => 3;

    public int? CancelStartupAfterRequests => 1;

    public void ConfigureNamespace(NamespaceOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = false;
        options.ClientRetry.MaxRetries = 0;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(60);
    }

    public void RegisterEntities(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<ReportGenerated>("reports");
        builder.AddTopic<OrderPlaced>("orders");
    }
}
