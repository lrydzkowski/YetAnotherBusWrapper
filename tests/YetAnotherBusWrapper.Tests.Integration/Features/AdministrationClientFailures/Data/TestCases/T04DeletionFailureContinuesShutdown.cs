using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

// Leaves CreateOnStartup off for the default namespace and sets a malformed administration connection string. Queue
// 'reports', topic 'orders' and subscription 'billing' already exist and turn on DeleteOnShutdown.
// Expect: the host starts and stops without an exception, one deletion error is logged for each of the three entities,
// and all of them still exist.
internal class T04DeletionFailureContinuesShutdown : IAdministrationClientFailuresTestCase
{
    public int TestCaseId => 4;

    public IReadOnlyList<string> ExistingQueues => ["reports"];

    public IReadOnlyList<string> ExistingTopics => ["orders"];

    public IReadOnlyList<ExistingSubscription> ExistingSubscriptions => [new("orders", "billing")];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = "not a connection string";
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
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.DeleteOnShutdown = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(options => options.DeleteOnShutdown = true)
                );
            }
        );
    }
}
