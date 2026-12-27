using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsValidation.Data.TestCases;

// Registers namespace 'billing' with an undefined TransportType and ClientRetry values out of range, and a queue and a
// topic that use it.
// Expect: Host start fails with one OptionsValidationException that names namespace 'billing', the TransportType, and
// each ClientRetry value.
internal class T38NamespaceWithInvalidClientOptions : IOptionsValidationTestCase
{
    public int TestCaseId => 38;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace("billing")
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.TransportType = (ServiceBusTransportType)99;
                    options.ClientRetry.MaxRetries = 101;
                    options.ClientRetry.TryTimeout = TimeSpan.FromHours(2);
                    options.ClientRetry.MaxDelay = TimeSpan.FromSeconds(-1);
                }
            );
        builder.AddQueue<OrderPlaced>(
            "invoices",
            queue =>
            {
                queue.UseNamespace("billing");
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName("invoices"));
            }
        );
        builder.AddTopic<OrderPlaced>(
            "invoice-events",
            topic =>
            {
                topic.UseNamespace("billing");
                topic.Options.Configure(options => options.TopicName = scope.GetTopicName("invoice-events"));
            }
        );
    }
}
