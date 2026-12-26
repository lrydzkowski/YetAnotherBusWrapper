using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers topic 'orders' in a callback without a topic name or subscriptions.
// Expect: Host starts, and the topic uses its logical entity name 'orders'.
internal class T34MissingTopicNameInCallback : IOptionsValidationTestCase
{
    public int TestCaseId => 34;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddTopic<OrderPlaced>("orders", _ => { });
    }
}
