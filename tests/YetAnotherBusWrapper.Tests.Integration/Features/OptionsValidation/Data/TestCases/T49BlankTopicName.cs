using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic whose TopicName is only whitespace.
// Expect: Host start fails with OptionsValidationException saying topic 'orders' has a blank TopicName.
internal class T49BlankTopicName : IOptionsValidationTestCase
{
    public int TestCaseId => 49;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(options => options.ConnectionString = scope.ConnectionString);
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(options => options.TopicName = "  ")
        );
    }
}
