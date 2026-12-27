using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a valid default namespace with a queue, and namespace 'billing' without connection settings and entities.
// Expect: Host starts, because no entity uses namespace 'billing'.
internal class T41UnusedNamespaceWithInvalidSettings : IOptionsValidationTestCase
{
    public int TestCaseId => 41;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(options => options.ConnectionString = scope.ConnectionString);
        builder.AddNamespace("billing");
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"));
            }
        );
    }
}
