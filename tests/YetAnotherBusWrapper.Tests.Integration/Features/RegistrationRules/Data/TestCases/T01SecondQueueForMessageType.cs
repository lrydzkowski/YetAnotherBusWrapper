using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then for queue 'orders-copy'.
// Expect: Registration fails with InvalidOperationException saying OrderPlaced can't be registered for queue
// 'orders-copy' because it is already registered for queue 'orders'.
internal class T01SecondQueueForMessageType : IRegistrationRulesTestCase
{
    public int TestCaseId => 1;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<OrderPlaced>("orders-copy");
    }
}
