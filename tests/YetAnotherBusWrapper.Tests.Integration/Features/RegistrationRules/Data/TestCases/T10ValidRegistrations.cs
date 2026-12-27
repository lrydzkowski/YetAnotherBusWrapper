using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers queue 'reports' with one queue consumer and topic 'order-events' with BillingConsumer and ShippingConsumer
// on separate subscriptions 'billing' and 'shipping'.
// Expect: Registration succeeds and the host is built without an exception.
internal class T10ValidRegistrations : IRegistrationRulesTestCase
{
    public int TestCaseId => 10;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<ReportGenerated>("reports", queue => queue.AddConsumer<RecordingConsumer<ReportGenerated>>());
        builder.AddTopic<OrderPlaced>(
            "order-events",
            topic =>
            {
                topic.AddSubscription<BillingConsumer>("billing");
                topic.AddSubscription<ShippingConsumer>("shipping");
            }
        );
    }
}
