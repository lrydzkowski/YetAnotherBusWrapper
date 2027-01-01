using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

// Runs two hosts one after the other with the default instance name provider and WEBSITE_INSTANCE_ID set. Each creates a
// queue, a topic, and a subscription with UseInstanceSuffix on and an AutoDeleteOnIdle of 1 hour set by the create
// options callback.
// Expect: Each host creates entities with its own random suffix, and no warning is logged.
internal class T02DefaultProviderWithAutoDeleteOnIdle : IInstanceSuffixTestCase
{
    public int TestCaseId => 2;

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
                        options.UseInstanceSuffix = true;
                    }
                );
                queue.ConfigureCreateOptions(options => options.AutoDeleteOnIdle = TimeSpan.FromHours(1));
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
                        options.UseInstanceSuffix = true;
                    }
                );
                topic.ConfigureCreateOptions(options => options.AutoDeleteOnIdle = TimeSpan.FromHours(1));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription =>
                    {
                        subscription.Options.Configure(
                            options =>
                            {
                                options.CreateOnStartup = true;
                                options.UseInstanceSuffix = true;
                            }
                        );
                        subscription.ConfigureCreateOptions(options => options.AutoDeleteOnIdle = TimeSpan.FromHours(1));
                    }
                );
            }
        );
    }
}
