using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace. Topic 'orders' already exists and turns the option off, and its
// subscription 'billing' leaves it unset.
// Expect: 'orders/billing' is created, because a subscription inherits from the namespace and not from its topic.
internal class T03TopicSettingOffWithNamespaceSettingOn : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 3;

    public IReadOnlyList<string> ExistingTopics => ["orders"];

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
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = false;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("billing");
            }
        );
    }
}
