using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with a Credential and a FullyQualifiedNamespace that contains a semicolon and EntityPath.
// Expect: Host start fails with OptionsValidationException saying the FullyQualifiedNamespace isn't a host name.
internal class T17TopicWithNamespaceContainingSemicolon : IOptionsValidationTestCase
{
    public int TestCaseId => 17;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "example.servicebus.windows.net;EntityPath=orders";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.TopicName = scope.GetTopicName("orders");
                }
            );
    }
}
