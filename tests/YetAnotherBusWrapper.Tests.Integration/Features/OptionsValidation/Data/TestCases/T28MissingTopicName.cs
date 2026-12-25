using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with a ConnectionString but no TopicName.
// Expect: Host start fails with OptionsValidationException saying topic 'orders' requires TopicName.
internal class T28MissingTopicName : IOptionsValidationTestCase
{
    public int TestCaseId => 28;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders").Configure(options => options.ConnectionString = scope.ConnectionString);
    }
}
