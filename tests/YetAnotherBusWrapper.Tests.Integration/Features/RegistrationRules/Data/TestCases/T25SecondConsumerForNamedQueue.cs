using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queues 'orders' and 'orders-copy', and BillingConsumer and ShippingConsumer for 'orders'.
// Expect: Registration fails with InvalidOperationException saying ShippingConsumer can't be registered for queue
// 'orders' because BillingConsumer is already registered for it.
internal class T25SecondConsumerForNamedQueue : IRegistrationRulesTestCase
{
    public int TestCaseId => 25;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<OrderPlaced>("orders-copy");
        builder.AddQueueConsumer<BillingConsumer, OrderPlaced>("orders");
        builder.AddQueueConsumer<ShippingConsumer, OrderPlaced>("orders");
    }
}
