using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders-copy', and for queue 'orders' with BillingConsumer and ShippingConsumer.
// Expect: Registration fails with InvalidOperationException saying ShippingConsumer can't be registered for queue
// 'orders' because BillingConsumer is already registered for it.
internal class T25SecondConsumerWithSeveralQueues : IRegistrationRulesTestCase
{
    public int TestCaseId => 25;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders-copy");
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
