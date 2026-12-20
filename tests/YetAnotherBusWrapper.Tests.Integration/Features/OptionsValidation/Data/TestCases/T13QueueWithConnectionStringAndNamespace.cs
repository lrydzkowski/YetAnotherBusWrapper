using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with both ConnectionString and FullyQualifiedNamespace set and no Credential.
// Expect: Host start fails with OptionsValidationException saying only one of ConnectionString and
// FullyQualifiedNamespace can be set and Credential is required with FullyQualifiedNamespace.
internal class T13QueueWithConnectionStringAndNamespace : IOptionsValidationTestCase
{
    public int TestCaseId => 13;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.FullyQualifiedNamespace = "example.servicebus.windows.net";
                    options.QueueName = scope.GetQueueName("orders");
                }
            );
    }
}
