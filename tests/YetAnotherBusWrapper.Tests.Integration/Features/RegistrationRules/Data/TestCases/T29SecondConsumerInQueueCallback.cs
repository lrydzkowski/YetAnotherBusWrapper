using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers queue 'orders' with BillingConsumer and ShippingConsumer in its callback.
// Expect: Registration fails with InvalidOperationException saying ShippingConsumer can't be registered for queue
// 'orders' because BillingConsumer is already registered for it.
internal class T29SecondConsumerInQueueCallback : IRegistrationRulesTestCase
{
    public int TestCaseId => 29;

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
