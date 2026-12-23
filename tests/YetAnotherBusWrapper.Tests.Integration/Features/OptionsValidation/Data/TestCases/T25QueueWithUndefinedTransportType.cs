using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a queue with a TransportType value that ServiceBusTransportType does not define.
// Expect: Host start fails with an OptionsValidationException that names queue 'orders' and the invalid TransportType.
internal class T25QueueWithUndefinedTransportType : IOptionsValidationTestCase
{
    public int TestCaseId => 25;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.QueueName = scope.GetQueueName("orders");
                    options.TransportType = (ServiceBusTransportType)99;
                }
            );
    }
}
