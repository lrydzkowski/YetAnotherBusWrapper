using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with QueueName but no ConnectionString.
// Expect: Host start fails with OptionsValidationException saying queue 'orders' requires ConnectionString.
internal class T01MissingConnectionString : IOptionsValidationTestCase
{
    public int TestCaseId => 1;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders").Configure(options => options.QueueName = scope.GetQueueName("orders"));
    }
}
