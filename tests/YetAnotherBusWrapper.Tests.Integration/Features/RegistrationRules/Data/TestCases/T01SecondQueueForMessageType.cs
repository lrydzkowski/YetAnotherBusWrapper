using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and then for queue 'orders-copy'.
// Expect: Registration succeeds and the host is built without an exception.
internal class T01SecondQueueForMessageType : IRegistrationRulesTestCase
{
    public int TestCaseId => 1;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<OrderPlaced>("orders-copy");
    }
}
