using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers the default namespace, which doesn't create entities, and namespace 'billing', which creates them on
// startup. The topic callback calls AddSubscription before UseNamespace("billing"). Sends one order to the topic.
// Expect: the topic and its subscription are both created because they take the setting from 'billing', the order is
// consumed, and all entities are healthy.
internal class T09NamespaceSetAfterSubscription : INamespacesTestCase
{
    public int TestCaseId => 9;

    public IReadOnlyList<string> ExistingQueues => [];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("order-events", new OrderPlaced("order-001", 1, OrderStatus.New), 1)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        builder.AddNamespace().Configure(context.Scope.ConfigureNamespace);
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    context.Scope.ConfigureNamespace(options);
                    options.CreateOnStartup = true;
                }
            );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("audit");
                topic.Options.Configure(
                    options => options.TopicName = context.Scope.GetTopicName("order-events")
                );
                topic.UseNamespace("billing");
            }
        );
    }

    public void ChangeSettingsAfterStart()
    {
    }
}
