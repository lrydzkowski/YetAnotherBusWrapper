using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid topic and a subscription consumer whose SubscriptionName is null.
// Expect: Host start fails with OptionsValidationException saying subscription 'orders/billing' requires
// SubscriptionName.
internal class T29MissingSubscriptionName : IOptionsValidationTestCase
{
    public int TestCaseId => 29;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.TopicName = scope.GetTopicName("orders");
                }
            );
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("billing")
            .Configure(options => options.SubscriptionName = null);
    }
}
