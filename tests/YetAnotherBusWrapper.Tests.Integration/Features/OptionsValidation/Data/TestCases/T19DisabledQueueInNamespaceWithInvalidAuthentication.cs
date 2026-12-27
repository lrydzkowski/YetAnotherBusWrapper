using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with ConnectionString, Credential, and an invalid FullyQualifiedNamespace all set,
// and a disabled queue that uses it.
// Expect: Host starts without errors because a namespace without enabled entities skips authentication validation.
internal class T19DisabledQueueInNamespaceWithInvalidAuthentication : IOptionsValidationTestCase
{
    public int TestCaseId => 19;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.FullyQualifiedNamespace = "sb://example.servicebus.windows.net/;";
                    options.Credential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddQueue<OrderPlaced>("orders", queue => queue.Options.Configure(options => options.Enabled = false));
    }
}
