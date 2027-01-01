using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationTimeouts.Data.TestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for queue 'reports' and topic 'orders', turns off
// retries, and uses an administration endpoint that never answers.
// Expect: StartAsync throws the timeout of the SDK after one creation error, which is for the queue. The topic is not
// requested.
internal class T02TimeoutFailsStartup : IAdministrationTimeoutsTestCase
{
    public int TestCaseId => 2;

    public int? CancelStartupAfterRequests => null;

    public void ConfigureNamespace(NamespaceOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
        options.ClientRetry.MaxRetries = 0;
        options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(5);
    }

    public void RegisterEntities(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<ReportGenerated>("reports");
        builder.AddTopic<OrderPlaced>("orders");
    }
}
