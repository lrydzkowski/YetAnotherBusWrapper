using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

// Turns on CreateOnStartup for the default namespace, leaves FailStartupOnProvisioningError off and sets a malformed
// administration connection string. The namespace has queue 'reports', topic 'orders' and subscription 'billing'. The
// topic and the subscription already exist.
// Expect: the host starts and stops, one creation error is logged for each of the three entities, and the queue is not
// created.
internal class T01CreationFailureContinuesStartup : IAdministrationClientFailuresTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<string> ExistingQueues => [];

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
                    options.CreateOnStartup = true;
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
