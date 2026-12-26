using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid topic with subscription 'billing' whose SubscriptionName is an empty string.
// Expect: Host start fails with OptionsValidationException saying subscription 'orders/billing' has a blank
// SubscriptionName.
internal class T50BlankSubscriptionName : IOptionsValidationTestCase
{
    public int TestCaseId => 50;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(options => options.ConnectionString = scope.ConnectionString);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                "billing",
                subscription => subscription.Options.Configure(options => options.SubscriptionName = string.Empty)
            )
        );
    }
}
