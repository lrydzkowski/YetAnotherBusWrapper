using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationClientFailures.Data.TestCases;

// Turns on CreateOnStartup for the default namespace, leaves FailStartupOnProvisioningError off and sets a malformed
// administration connection string. Topic 'orders' turns on FailStartupOnProvisioningError, and queue 'reports' leaves
// it unset.
// Expect: a creation error is logged for the queue and then for the topic, and StartAsync throws the FormatException of
// the SDK. No entity is created.
internal class T03CreationFailureOfRequiredTopicFailsStartup : IAdministrationClientFailuresTestCase
{
    public int TestCaseId => 3;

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
                }
            );
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("reports"))
        );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(
                options =>
                {
                    options.TopicName = scope.GetTopicName("orders");
                    options.FailStartupOnProvisioningError = true;
                }
            )
        );
    }
}
