using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace and leaves FailStartupOnProvisioningError unset. Topic 'orders'
// turns it on. The create options callback of subscription 'billing' throws.
// Expect: the host starts, the failure to create 'orders/billing' is logged as an error, and 'orders' exists without
// subscriptions.
internal class T09SubscriptionFailureWithNamespaceSettingOff : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 9;

    public IReadOnlyList<string> ExistingTopics => [];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.CreateOnStartup = true;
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
                        options.FailStartupOnProvisioningError = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.ConfigureCreateOptions(
                        _ => throw new InvalidOperationException("Create options rejected.")
                    )
                );
            }
        );
    }
}
