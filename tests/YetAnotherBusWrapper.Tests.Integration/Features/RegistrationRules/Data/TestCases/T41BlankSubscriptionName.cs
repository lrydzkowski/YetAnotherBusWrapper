using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a subscription whose logical name contains only a space.
// Expect: Registration fails with ArgumentException about the 'subscriptionLogicalName' parameter.
internal class T41BlankSubscriptionName : IRegistrationRulesTestCase
{
    public int TestCaseId => 41;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic => topic.AddSubscription<RecordingConsumer<OrderPlaced>>(" ")
        );
    }
}
