using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a disabled queue with ConnectionString, Credential, and an invalid FullyQualifiedNamespace all set.
// Expect: Host starts without errors because a disabled queue skips authentication validation.
internal class T19DisabledQueueWithInvalidAuthenticationSettings : IOptionsValidationTestCase
{
    public int TestCaseId => 19;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.Enabled = false;
                    options.ConnectionString = scope.ConnectionString;
                    options.FullyQualifiedNamespace = "sb://example.servicebus.windows.net/;";
                    options.Credential = Substitute.For<TokenCredential>();
                }
            );
    }
}
