using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with TopicName but no ConnectionString or FullyQualifiedNamespace.
// Expect: Host start fails with OptionsValidationException saying topic 'orders' requires ConnectionString.
internal class T12TopicWithoutConnectionStringOrNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 12;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders").Configure(options => options.TopicName = scope.GetTopicName("orders"));
    }
}
