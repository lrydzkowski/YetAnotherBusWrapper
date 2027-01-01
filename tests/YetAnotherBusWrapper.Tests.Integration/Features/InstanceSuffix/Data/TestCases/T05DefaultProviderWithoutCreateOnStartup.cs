using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

// Runs two hosts one after the other with the default instance name provider and WEBSITE_INSTANCE_ID set. Each has a
// queue, a topic, and a subscription with UseInstanceSuffix on. The queue leaves CreateOnStartup unset, so it uses the
// namespace default (off), and the topic and the subscription turn it off.
// Expect: No entity is created. Each host logs one warning for each entity, which says that the entity can't exist in
// advance and suggests CreateOnStartup or EnvironmentInstanceNameProvider.
internal class T05DefaultProviderWithoutCreateOnStartup : IInstanceSuffixTestCase
{
    public int TestCaseId => 5;

    public string WebsiteInstanceId => "website-instance-01";

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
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
