using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' twice.
// Expect: Registration fails with InvalidOperationException saying queue 'orders' is already registered for
// OrderPlaced.
internal class T23SameQueueTwice : IRegistrationRulesTestCase
{
    public int TestCaseId => 23;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<OrderPlaced>("orders");
    }
}
