using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with a subscription. The topic uses namespace 'billing', which isn't registered.
// Expect: Host start fails with InvalidOperationException that names topic 'invoice-events', namespace 'billing', and
// the missing AddNamespace call.
internal class T40TopicWithUnregisteredNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 40;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>(
            "invoice-events",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("invoice-events"));
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "audit",
                    subscription => subscription.Options.Configure(options => options.SubscriptionName = "audit")
                );
            }
        );
    }
}
