using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for the default namespace and sets a malformed
// administration connection string. Queue 'reports' turns on DeleteOnShutdown.
// Expect: a creation error and then a deletion error from the startup rollback are logged for the queue, and StartAsync
// throws the original FormatException of the SDK.
internal class T06DeletionFailureDuringStartupRollback : IAdministrationClientFailuresTestCase
{
    public int TestCaseId => 6;

    public IReadOnlyList<string> ExistingQueues => [];

    public IReadOnlyList<string> ExistingTopics => [];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = "not a connection string";
                    options.CreateOnStartup = true;
                    options.FailStartupOnProvisioningError = true;
                }
            );
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue => queue.Options.Configure(
                options =>
                {
                    options.QueueName = scope.GetQueueName("reports");
                    options.DeleteOnShutdown = true;
                }
            )
        );
    }
}
