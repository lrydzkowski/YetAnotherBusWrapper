using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic without TopicName in a valid default namespace.
// Expect: Host starts, and the topic uses its logical entity name 'orders'.
internal class T28MissingTopicName : IOptionsValidationTestCase
{
    public int TestCaseId => 28;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>("orders");
    }
}
