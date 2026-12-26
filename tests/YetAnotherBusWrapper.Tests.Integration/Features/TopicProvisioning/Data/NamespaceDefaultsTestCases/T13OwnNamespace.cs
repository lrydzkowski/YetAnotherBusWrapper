using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for the default namespace. All topics use namespace
// 'own', which leaves both options off. Topic 'orders' already exists, its subscription 'billing' leaves both options
// unset, and its subscription 'shipping' turns on CreateOnStartup. Topic 'refunds' leaves both options unset, and topic
// 'returns' turns on CreateOnStartup. The create options callbacks of 'shipping' and 'returns' throw.
// Expect: the host starts, 'orders/billing' and 'refunds' aren't created, and the failures to create 'returns' and
// 'orders/shipping' are logged as errors.
internal class T13OwnNamespace : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 13;

    public IReadOnlyList<string> ExistingTopics => ["orders"];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.CreateOnStartup = true;
                    options.FailStartupOnProvisioningError = true;
                }
            );
        builder.AddNamespace("own")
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
                topic.UseNamespace("own");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("billing");
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "shipping",
                    subscription =>
                    {
                        subscription.Options.Configure(options => options.CreateOnStartup = true);
                        subscription.ConfigureCreateOptions(
                            _ => throw new InvalidOperationException("Create options rejected.")
                        );
                    }
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            "refunds",
            topic =>
            {
                topic.UseNamespace("own");
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("refunds"));
            }
        );
        builder.AddTopic<OrderPlaced>(
            "returns",
            topic =>
            {
                topic.UseNamespace("own");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("returns");
                        options.CreateOnStartup = true;
                    }
                );
                topic.ConfigureCreateOptions(_ => throw new InvalidOperationException("Create options rejected."));
            }
        );
    }
}
