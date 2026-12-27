using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup and FailStartupOnProvisioningError for the default namespace. Subscription 'billing' turns
// the second option off, and its create options callback throws.
// Expect: the host starts, the failure to create 'orders/billing' is logged as an error, and 'orders' exists without
// subscriptions.
internal class T10SubscriptionFailureWithNamespaceSettingOnOverridden : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 10;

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
                    options.FailStartupOnProvisioningError = true;
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription =>
                    {
                        subscription.Options.Configure(options => options.FailStartupOnProvisioningError = false);
                        subscription.ConfigureCreateOptions(
                            _ => throw new InvalidOperationException("Create options rejected.")
                        );
                    }
                );
            }
        );
    }
}
