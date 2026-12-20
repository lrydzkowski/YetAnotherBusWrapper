using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers queue 'orders' for OrderPlaced and then the same queue name for ReportGenerated.
// Expect: Registration fails with InvalidOperationException saying queue 'orders' can't be registered for
// ReportGenerated because it is already registered for OrderPlaced.
internal class T12SecondMessageTypeForQueue : IRegistrationRulesTestCase
{
    public int TestCaseId => 12;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>("orders");
        builder.AddQueue<ReportGenerated>("orders");
    }
}
