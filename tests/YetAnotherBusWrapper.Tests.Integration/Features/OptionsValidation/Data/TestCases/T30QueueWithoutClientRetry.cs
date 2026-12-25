using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with ClientRetry set to null.
// Expect: Host start fails with OptionsValidationException saying queue 'orders' requires ClientRetry.
internal class T30QueueWithoutClientRetry : IOptionsValidationTestCase
{
    public int TestCaseId => 30;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.QueueName = scope.GetQueueName("orders");
                    options.ClientRetry = null!;
                }
            );
    }
}
