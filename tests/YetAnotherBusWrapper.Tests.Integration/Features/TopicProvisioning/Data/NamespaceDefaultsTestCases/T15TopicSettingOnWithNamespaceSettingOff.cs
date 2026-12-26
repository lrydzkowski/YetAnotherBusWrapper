using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Leaves CreateOnStartup unset for the default namespace. Topic 'orders' turns the option on, and its subscription
// 'shipping' leaves it unset.
// Expect: 'orders' is created without subscriptions, because a subscription inherits from the namespace and not from
// its topic.
internal class T15TopicSettingOnWithNamespaceSettingOff : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 15;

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
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("shipping");
            }
        );
    }
}
