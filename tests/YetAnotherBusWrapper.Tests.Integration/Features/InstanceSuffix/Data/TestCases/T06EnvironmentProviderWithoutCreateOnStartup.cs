using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

// Runs two hosts one after the other with EnvironmentInstanceNameProvider and WEBSITE_INSTANCE_ID set to
// "website-instance-01". Each has a queue, a topic, and a subscription with UseInstanceSuffix on. The queue leaves
// CreateOnStartup unset, so it uses the namespace default (off), and the topic and the subscription turn it off.
// Expect: No entity is created and no warning is logged, because the entities can be created in advance under names
// with the suffix "website-instance-01".
internal class T06EnvironmentProviderWithoutCreateOnStartup : IInstanceSuffixTestCase
{
    public int TestCaseId => 6;

    public string WebsiteInstanceId => "website-instance-01";

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.UseInstanceNameProvider<EnvironmentInstanceNameProvider>();
        builder.AddQueue<OrderPlaced>(
            scope.GetQueueName("orders"),
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = null;
                        options.UseInstanceSuffix = true;
                    }
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("order-events"),
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.CreateOnStartup = false;
                        options.UseInstanceSuffix = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription =>
                    {
                        subscription.Options.Configure(
                            options =>
                            {
                                options.CreateOnStartup = false;
                                options.UseInstanceSuffix = true;
                            }
                        );
                    }
                );
            }
        );
    }
}
