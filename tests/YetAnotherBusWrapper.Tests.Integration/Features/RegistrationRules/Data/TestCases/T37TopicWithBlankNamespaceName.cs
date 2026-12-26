using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.RegistrationRules.Data.TestCases;

// Registers a topic that uses a namespace whose name contains only a space.
// Expect: Registration fails with ArgumentException about the 'name' parameter.
internal class T37TopicWithBlankNamespaceName : IRegistrationRulesTestCase
{
    public int TestCaseId => 37;

    public void Register(YetAnotherBusWrapperBuilder builder)
    {
        builder.AddTopic<OrderPlaced>("order-events", topic => topic.UseNamespace(" "));
    }
}
