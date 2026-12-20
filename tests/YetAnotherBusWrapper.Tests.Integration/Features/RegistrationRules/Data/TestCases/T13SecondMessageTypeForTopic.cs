using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers topic 'orders' for OrderPlaced and then the same topic name for ReportGenerated.
// Expect: Registration fails with InvalidOperationException saying topic 'orders' can't be registered for
// ReportGenerated because it is already registered for OrderPlaced.
internal class T13SecondMessageTypeForTopic : IRegistrationRulesTestCase
{
    public int TestCaseId => 13;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("orders");
        builder.AddTopic<ReportGenerated>("orders");
    }
}
