using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TopicProvisioning.Data.NamespaceDefaultsTestCases;

// Turns on CreateOnStartup for namespace 'billing' only. Topic 'invoices' with subscription 'audit' uses 'billing', and
// topic 'orders' uses the default namespace.
// Expect: only 'invoices' and 'invoices/audit' are created.
internal class T12NamedNamespace : INamespaceTopicDefaultsTestCase
{
    public int TestCaseId => 12;

    public IReadOnlyList<string> ExistingTopics => [];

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
        builder.AddNamespace("billing")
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
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"));
            }
        );
        builder.AddTopic<OrderPlaced>(
            "invoices",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("invoices"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("audit");
            }
        );
    }
}
