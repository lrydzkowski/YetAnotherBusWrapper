using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

// Registers namespace 'broken' with a malformed administration connection string and namespace 'valid' with a valid one.
// Queue 'reports' uses 'broken' and is registered before queue 'orders', which uses 'valid'. Both queues already exist
// and turn on DeleteOnShutdown.
// Expect: the host starts and stops without an exception, a deletion error is logged for 'reports', which still exists,
// and 'orders' is deleted.
internal class T05DeletionFailureInOneOfTwoNamespaces : IAdministrationClientFailuresTestCase
{
    public int TestCaseId => 5;

    public IReadOnlyList<string> ExistingQueues => ["reports", "orders"];

    public IReadOnlyList<string> ExistingTopics => [];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace("broken")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = "not a connection string";
                }
            );
        builder.AddNamespace("valid")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue =>
            {
                queue.UseNamespace("broken");
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("reports");
                        options.DeleteOnShutdown = true;
                    }
                );
            }
        );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.UseNamespace("valid");
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.DeleteOnShutdown = true;
                    }
                );
            }
        );
    }
}
