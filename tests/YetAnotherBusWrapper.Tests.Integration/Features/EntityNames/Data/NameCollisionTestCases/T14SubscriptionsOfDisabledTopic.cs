using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers a disabled topic with two enabled subscriptions that have the same SubscriptionName. All entities are set
// to be created on startup.
// Expect: The host starts, no entity is created, and each consumer logs that it was not started because the entity is
// disabled.
internal class T14SubscriptionsOfDisabledTopic : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 14;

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
                        options.Enabled = false;
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "shared";
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                        }
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "shipping",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "shared";
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                        }
                    )
                );
            }
        );
    }
}
