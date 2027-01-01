using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.NameCollisionTestCases;

// Registers a topic with two subscriptions with UseInstanceSuffix on and instance name "fixed-instance-01". Their
// logical names fit in 50 characters, have the same first 40 characters, and don't fit with the instance suffix. All
// entities are created on startup.
// Expect: Both cuts are logged as warnings, host start throws InvalidOperationException with the entity kind, both
// logical entity names, the shared topic and subscription name and the default namespace, and no entity is created.
internal class T10SubscriptionNamesEqualAfterCutting : IEntityNameCollisionsTestCase
{
    public int TestCaseId => 10;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.UseInstanceNameProvider<FixedInstanceNameProvider>();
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
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    $"{new string('a', 40)}-billing",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                            options.UseInstanceSuffix = true;
                        }
                    )
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    $"{new string('a', 40)}-shipping",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.CreateOnStartup = true;
                            options.DeleteOnShutdown = true;
                            options.UseInstanceSuffix = true;
                        }
                    )
                );
            }
        );
    }
}
