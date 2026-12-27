using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.SlowConnectionTestCases;

// Consumes one order from a subscription that is deleted on shutdown together with its topic, then stops and disposes
// the host while the broker's responses arrive late. The second concurrent call keeps waiting for a message, so the
// receiver has unused credit.
// Expect: The receiver closes before the subscription is deleted, so stopping and disposing the host throws nothing.
internal class T02SubscriptionDeletedOnShutdown : ISlowConnectionTestCase
{
    public int TestCaseId => 2;

    public TimeSpan ResponseDelayDuringShutdown => TimeSpan.FromMilliseconds(500);

    public OrderPlaced Order => new("order-001", 1, OrderStatus.New);

    public void RegisterEntity(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("order-events");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "audit";
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                            options.MaxConcurrentCalls = 2;
                        }
                    )
                );
            }
        );
    }
}
