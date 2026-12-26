using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with both ConnectionString and Credential set, and a topic that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace sets Credential, which can't be
// used with ConnectionString.
internal class T15NamespaceWithConnectionStringAndCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 15;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.Credential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName("orders"))
        );
    }
}
