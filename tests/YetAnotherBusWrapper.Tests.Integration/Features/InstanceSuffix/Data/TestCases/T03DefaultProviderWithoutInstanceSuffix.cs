using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

// Runs two hosts one after the other with the default instance name provider and WEBSITE_INSTANCE_ID set. Each has a
// queue, a topic, and a subscription without UseInstanceSuffix and without AutoDeleteOnIdle.
// Expect: The first host creates the entities without a suffix, the second host finds them, and no warning is logged.
internal class T03DefaultProviderWithoutInstanceSuffix : IInstanceSuffixTestCase
{
    public int TestCaseId => 3;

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
                        options.CreateOnStartup = true;
                        options.UseInstanceSuffix = false;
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
                        options.CreateOnStartup = true;
                        options.UseInstanceSuffix = false;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription =>
                    {
                        subscription.Options.Configure(
                            options =>
                            {
                                options.CreateOnStartup = true;
                                options.UseInstanceSuffix = false;
                            }
                        );
                    }
                );
            }
        );
    }
}
