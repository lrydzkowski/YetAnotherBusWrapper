using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data.TestCases;

// Cancels startup during the second administration request for queue 'reports', after the first one timed out. The
// queue is the only entity, and FailStartupOnProvisioningError is off.
// Expect: StartAsync throws the AggregateException of the SDK instead of starting the host, and no creation error is
// logged.
internal class T05CancelledStartupDuringRetry : IAdministrationTimeoutsTestCase
{
    public int TestCaseId => 5;

    public int? CancelStartupAfterRequests => 2;

    public void ConfigureNamespace(NamespaceOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = false;
        options.ClientRetry.MaxRetries = 1;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(5);
    }

    public void RegisterEntities(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<ReportGenerated>("reports");
    }
}
