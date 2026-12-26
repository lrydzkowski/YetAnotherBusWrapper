using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue without QueueName in a valid default namespace.
// Expect: Host starts, and the queue uses its logical entity name 'orders'.
internal class T02MissingQueueName : IOptionsValidationTestCase
{
    public int TestCaseId => 2;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<OrderPlaced>("orders");
    }
}
