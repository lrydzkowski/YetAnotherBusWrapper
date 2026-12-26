using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for the default namespace and leaves FailStartupOnProvisioningError unset. Topic 'orders'
// turns it on, and its create options callback throws.
// Expect: StartAsync throws InvalidOperationException 'Create options rejected.', the failure to create 'orders' is
// logged as an error, and no topic exists.
internal class T07TopicFailureWithNamespaceSettingOffOverridden : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 7;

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
                topic.ConfigureCreateOptions(_ => throw new InvalidOperationException("Create options rejected."));
            }
        );
    }
}
