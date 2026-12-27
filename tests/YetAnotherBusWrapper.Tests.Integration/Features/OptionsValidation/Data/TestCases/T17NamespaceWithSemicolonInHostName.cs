using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with a Credential and a FullyQualifiedNamespace that contains a semicolon and
// EntityPath, and a topic that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace has a FullyQualifiedNamespace
// that isn't a host name.
internal class T17NamespaceWithSemicolonInHostName : IOptionsValidationTestCase
{
    public int TestCaseId => 17;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "example.servicebus.windows.net;EntityPath=orders";
                    options.Credential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"))
        );
    }
}
