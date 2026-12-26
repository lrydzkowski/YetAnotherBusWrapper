using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data.TestCases;

// Registers topic 'order-events' in one callback with its options, ConfigureMessage, ConfigureCreateOptions, and
// subscriptions 'billing' and 'shipping', each with its own create options, then sends one order.
// Expect: the topic is created with duplicate detection, the subscriptions are created with lock durations of 45 and 50
// seconds, and both consumers receive the order with the 'order-id' application property.
internal class T02TopicWithSubscriptions : IEntityBuildersTestCase
{
    public int TestCaseId => 2;

    public IReadOnlyList<SentOrder> Orders =>
    [
        new(null, new OrderPlaced("order-001", 1, OrderStatus.New), 2)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("order-events");
                        options.CreateOnStartup = true;
                    }
                );
                topic.ConfigureMessage(
                    (message, order) => message.ApplicationProperties["order-id"] = order.OrderId
                );
                topic.ConfigureCreateOptions(options => options.RequiresDuplicateDetection = true);
                topic.AddSubscription<BillingConsumer>(
                    "billing",
                    subscription =>
                    {
                        subscription.Options.Configure(
                            options =>
                            {
                                options.SubscriptionName = "billing";
                                options.CreateOnStartup = true;
                            }
                        );
                        subscription.ConfigureCreateOptions(
                            options => options.LockDuration = TimeSpan.FromSeconds(45)
                        );
                    }
                );
                topic.AddSubscription<ShippingConsumer>(
                    "shipping",
                    subscription =>
                    {
                        subscription.Options.Configure(
                            options =>
                            {
                                options.SubscriptionName = "shipping";
                                options.CreateOnStartup = true;
                            }
                        );
                        subscription.ConfigureCreateOptions(
                            options => options.LockDuration = TimeSpan.FromSeconds(50)
                        );
                    }
                );
            }
        );
    }
}
