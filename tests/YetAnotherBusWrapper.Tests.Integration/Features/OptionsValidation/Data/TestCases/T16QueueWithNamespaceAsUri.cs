using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with a Credential and a FullyQualifiedNamespace given as an sb:// URI.
// Expect: Host start fails with OptionsValidationException saying the FullyQualifiedNamespace isn't a host name.
internal class T16QueueWithNamespaceAsUri : IOptionsValidationTestCase
{
    public int TestCaseId => 16;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "sb://example.servicebus.windows.net/";
                    options.Credential = Substitute.For<TokenCredential>();
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
