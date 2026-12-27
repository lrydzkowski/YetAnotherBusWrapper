using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers queue 'orders' for OrderPlaced with two queue consumers, BillingConsumer and ShippingConsumer.
// Expect: Registration fails with InvalidOperationException saying ShippingConsumer can't be registered for queue
// 'orders' because BillingConsumer is already registered for it.
internal class T11SecondQueueConsumer : IRegistrationRulesTestCase
{
    public int TestCaseId => 11;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.AddConsumer<BillingConsumer>();
                queue.AddConsumer<ShippingConsumer>();
            }
        );
    }
}
