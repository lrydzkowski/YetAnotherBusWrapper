using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without ConnectionString or FullyQualifiedNamespace, and a topic that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace requires ConnectionString,
// or FullyQualifiedNamespace with Credential.
internal class T12TopicInNamespaceWithoutConnection : IOptionsValidationTestCase
{
    public int TestCaseId => 12;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"))
        );
    }
}
