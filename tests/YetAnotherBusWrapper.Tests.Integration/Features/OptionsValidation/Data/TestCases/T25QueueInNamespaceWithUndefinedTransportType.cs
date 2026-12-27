using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers the default namespace with a TransportType value that ServiceBusTransportType does not define, and a queue
// that uses it.
// Expect: Host start fails with an OptionsValidationException that names the default namespace and the invalid
// TransportType.
internal class T25QueueInNamespaceWithUndefinedTransportType : IOptionsValidationTestCase
{
    public int TestCaseId => 25;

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
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = scope.GetQueueName("orders"))
        );
    }
}
