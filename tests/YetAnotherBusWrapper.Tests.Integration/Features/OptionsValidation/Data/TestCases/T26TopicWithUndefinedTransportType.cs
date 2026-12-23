using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers a topic with a TransportType value that ServiceBusTransportType does not define.
// Expect: Host start fails with an OptionsValidationException that names topic 'orders' and the invalid TransportType.
internal class T26TopicWithUndefinedTransportType : IOptionsValidationTestCase
{
    public int TestCaseId => 26;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddTopic<OrderPlaced>("orders")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.TopicName = scope.GetTopicName("orders");
                    options.TransportType = (ServiceBusTransportType)99;
                }
            );
    }
}
