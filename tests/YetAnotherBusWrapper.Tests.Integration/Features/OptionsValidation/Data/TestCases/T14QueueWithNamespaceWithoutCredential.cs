using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with FullyQualifiedNamespace but no Credential.
// Expect: Host start fails with OptionsValidationException saying queue 'orders' requires Credential when
// FullyQualifiedNamespace is set.
internal class T14QueueWithNamespaceWithoutCredential : IOptionsValidationTestCase
{
    public int TestCaseId => 14;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.FullyQualifiedNamespace = "example.servicebus.windows.net";
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
