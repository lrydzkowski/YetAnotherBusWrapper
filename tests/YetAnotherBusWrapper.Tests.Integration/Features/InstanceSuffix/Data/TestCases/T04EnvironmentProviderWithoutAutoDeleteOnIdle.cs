using YetAnotherBusWrapper.Naming;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.InstanceSuffix.Data.TestCases;

// Runs two hosts one after the other with EnvironmentInstanceNameProvider and WEBSITE_INSTANCE_ID set to
// "website-instance-01". Each has a queue, a topic, and a subscription with UseInstanceSuffix on and without
// AutoDeleteOnIdle.
// Expect: The first host creates the entities with the suffix "website-instance-01", the second host finds them under
// the same names, and no warning is logged.
internal class T04EnvironmentProviderWithoutAutoDeleteOnIdle : IInstanceSuffixTestCase
{
    public int TestCaseId => 4;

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
