using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' twice with callbacks, each with a consumer.
// Expect: Registration fails with InvalidOperationException saying queue 'orders' is already registered for
// OrderPlaced.
internal class T28SameQueueTwiceWithCallbacks : IRegistrationRulesTestCase
{
    public int TestCaseId => 28;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders", queue => queue.AddConsumer<BillingConsumer>());
        builder.AddQueue<OrderPlaced>("orders", queue => queue.AddConsumer<ShippingConsumer>());
    }
}
