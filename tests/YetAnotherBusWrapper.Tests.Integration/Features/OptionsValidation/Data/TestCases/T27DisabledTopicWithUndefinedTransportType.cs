using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a disabled topic with a TransportType value that ServiceBusTransportType does not define.
// Expect: Host starts without errors because disabled entities skip validation.
internal class T27DisabledTopicWithUndefinedTransportType : IOptionsValidationTestCase
{
    public int TestCaseId => 27;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.Enabled = false;
                    options.ConnectionString = scope.ConnectionString;
                    options.TopicName = scope.GetTopicName("orders");
                    options.TransportType = (ServiceBusTransportType)99;
                }
            );
    }
}
