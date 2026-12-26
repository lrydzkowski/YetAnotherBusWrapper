using Azure.Core;
using NSubstitute;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with a Credential and a FullyQualifiedNamespace given as an sb:// URI, and a queue
// that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace has a FullyQualifiedNamespace
// that isn't a host name.
internal class T16NamespaceWithUriAsHostName : IOptionsValidationTestCase
{
    public int TestCaseId => 16;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "sb://example.servicebus.windows.net/";
                    options.Credential = Substitute.For<TokenCredential>();
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
