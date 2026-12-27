using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without connection settings, and a queue and a topic that use it.
// Expect: Host start fails with one OptionsValidationException that names the default namespace once and the missing
// ConnectionString.
internal class T36DefaultNamespaceWithoutConnection : IOptionsValidationTestCase
{
    public int TestCaseId => 36;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
            }
        );
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("order-events"));
            }
        );
    }
}
