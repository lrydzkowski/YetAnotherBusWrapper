using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a queue whose logical name contains only a space.
// Expect: Registration fails with ArgumentException about the 'logicalEntityName' parameter.
internal class T39BlankQueueName : IRegistrationRulesTestCase
{
    public int TestCaseId => 39;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddQueue<OrderPlaced>(" ");
    }
}
