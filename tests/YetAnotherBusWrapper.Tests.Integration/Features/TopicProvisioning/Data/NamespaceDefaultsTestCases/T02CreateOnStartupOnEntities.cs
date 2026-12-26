using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Leaves CreateOnStartup unset for the default namespace. Topic 'orders' and its subscription 'billing' turn the option
// on, and topic 'refunds' leaves it unset.
// Expect: only 'orders' and 'orders/billing' are created, and they remain after the host stops.
internal class T02CreateOnStartupOnEntities : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 2;

    public IReadOnlyList<string> ExistingTopics => [];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(options => options.CreateOnStartup = true)
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            "refunds",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("refunds"));
            }
        );
    }
}
