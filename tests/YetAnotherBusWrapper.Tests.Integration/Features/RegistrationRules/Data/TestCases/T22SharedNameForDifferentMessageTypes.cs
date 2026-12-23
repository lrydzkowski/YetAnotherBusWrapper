using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers OrderPlaced for queue 'orders' and ReportGenerated for topic 'orders'.
// Expect: Registration succeeds and the host is built without an exception.
internal class T22SharedNameForDifferentMessageTypes : IRegistrationRulesTestCase
{
    public int TestCaseId => 22;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddTopic<ReportGenerated>("orders");
    }
}
