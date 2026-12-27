using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a topic whose logical name contains only a space.
// Expect: Registration fails with ArgumentException about the 'logicalEntityName' parameter.
internal class T40BlankTopicName : IRegistrationRulesTestCase
{
    public int TestCaseId => 40;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>(" ");
    }
}
