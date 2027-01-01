using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

// Runs two hosts one after the other with the default instance name provider and WEBSITE_INSTANCE_ID set. Each creates a
// queue, a topic, and a subscription with UseInstanceSuffix on and without AutoDeleteOnIdle.
// Expect: All entities of one host share a random suffix of 16 hex characters, the second host has a different suffix,
// the entities of both hosts are left, and one warning is logged for each created entity.
internal class T01DefaultProviderWithoutAutoDeleteOnIdle : IInstanceSuffixTestCase
{
    public int TestCaseId => 1;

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
                    }
                );
            }
        );
    }
}
