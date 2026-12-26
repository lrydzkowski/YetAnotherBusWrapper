using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with a TransportType value that ServiceBusTransportType does not define, and a
// disabled topic that uses it.
// Expect: Host starts without errors because a namespace without enabled entities skips validation.
internal class T27DisabledTopicInNamespaceWithUndefinedTransportType : IOptionsValidationTestCase
{
    public int TestCaseId => 27;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.TransportType = (ServiceBusTransportType)99;
                }
            );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic => topic.Options.Configure(
                options =>
                {
                    options.Enabled = false;
                    options.TopicName = scope.GetTopicName("orders");
                }
            )
        );
    }
}
