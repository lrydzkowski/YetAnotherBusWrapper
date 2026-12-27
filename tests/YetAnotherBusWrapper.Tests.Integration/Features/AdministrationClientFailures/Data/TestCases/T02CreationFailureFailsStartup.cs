using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for the default namespace and sets a malformed
// administration connection string. The namespace has queue 'reports', topic 'orders' and subscription 'billing'.
// Expect: StartAsync throws the FormatException of the SDK after one creation error, which is for the queue. No entity
// is created.
internal class T02CreationFailureFailsStartup : IAdministrationClientFailuresTestCase
{
    public int TestCaseId => 2;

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
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("reports"))
        );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("billing");
            }
        );
    }
}
