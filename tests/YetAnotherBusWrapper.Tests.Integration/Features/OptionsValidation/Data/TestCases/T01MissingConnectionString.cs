using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace without ConnectionString, and a queue with QueueName that uses it.
// Expect: Host start fails with OptionsValidationException saying the default namespace requires ConnectionString,
// or FullyQualifiedNamespace with Credential.
internal class T01MissingConnectionString : IOptionsValidationTestCase
{
    public int TestCaseId => 1;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace();
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
