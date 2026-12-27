using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a disabled queue and a disabled topic that use namespace 'billing', which isn't registered.
// Expect: Host starts, because the entities are disabled.
internal class T43DisabledEntitiesWithUnregisteredNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 43;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("invoices");
                        options.Enabled = false;
                    }
                );
            }
        );
        builder.AddTopic<OrderPlaced>(
            "invoice-events",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("invoice-events");
                        options.Enabled = false;
                    }
                );
            }
        );
    }
}
