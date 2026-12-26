using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with both ConnectionString and FullyQualifiedNamespace set and no Credential, and a
// queue that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace can set only one of
// ConnectionString and FullyQualifiedNamespace, and that Credential is required with FullyQualifiedNamespace.
internal class T13NamespaceWithConnectionStringAndHostName : IOptionsValidationTestCase
{
    public int TestCaseId => 13;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.FullyQualifiedNamespace = "example.servicebus.windows.net";
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
