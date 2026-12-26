using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without connection settings, and a disabled queue and a disabled topic that use it.
// Expect: Host starts, because no enabled entity uses the namespace.
internal class T42InvalidNamespaceWithDisabledEntities : IOptionsValidationTestCase
{
    public int TestCaseId => 42;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.Enabled = false;
                    }
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("order-events");
                        options.Enabled = false;
                    }
                );
            }
        );
    }
}
