using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace. Topic 'orders' and its subscription 'billing' leave the option
// unset, and topic 'refunds' turns it off.
// Expect: only 'orders' and 'orders/billing' are created, and they remain after the host stops.
internal class T01CreateOnStartupInNamespace : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 1;

    public IReadOnlyList<string> ExistingTopics => [];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.CreateOnStartup = true;
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("billing");
            }
        );
        builder.AddTopic<OrderPlaced>(
            "refunds",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("refunds");
                        options.CreateOnStartup = false;
                    }
                );
            }
        );
    }
}
