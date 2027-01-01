using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with a blank TopicName, a subscription 'billing' with MaxDeliveryCount 0, and a valid subscription
// 'shipping'.
// Expect: Host start fails with an AggregateException that holds exactly two failures: one for topic 'orders' and one
// for subscription 'orders/billing'.
internal class T60InvalidTopicWithInvalidAndValidSubscription : IOptionsValidationTestCase
{
    public int TestCaseId => 60;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(options => options.TopicName = " ");
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                    "billing",
                    subscription => subscription.Options.Configure(options => options.MaxDeliveryCount = 0)
                );
                topic.AddSubscription<RecordingConsumer<OrderPlaced>>("shipping");
            }
        );
    }
}
