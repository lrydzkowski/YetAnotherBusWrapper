using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with FullyQualifiedNamespace but no Credential, and a queue that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace requires Credential when
// FullyQualifiedNamespace is set.
internal class T14NamespaceWithHostNameWithoutCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 14;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(options => options.FullyQualifiedNamespace = "example.servicebus.windows.net");
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
