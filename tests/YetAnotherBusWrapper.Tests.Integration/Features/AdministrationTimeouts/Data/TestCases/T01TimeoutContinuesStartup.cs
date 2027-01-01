using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data.TestCases;

// Turns on CreateOnStartup for queue 'reports' and topic 'orders', turns off retries and
// FailStartupOnProvisioningError, and uses an administration endpoint that never answers.
// Expect: the host starts, and one creation error is logged for each of the two entities.
internal class T01TimeoutContinuesStartup : IAdministrationTimeoutsTestCase
{
    public int TestCaseId => 1;

    public int? CancelStartupAfterRequests => null;

    public void ConfigureNamespace(NamespaceOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = false;
        options.ClientRetry.MaxRetries = 0;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(5);
    }

    public void RegisterEntities(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<ReportGenerated>("reports");
        builder.AddTopic<OrderPlaced>("orders");
    }
}
