using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers the default namespace, whose TransportType is bound from configuration as AmqpWebSockets, on an endpoint
// that accepts only WebSockets and a queue with a consumer that uses it. The queue already holds one order.
// Expect: the consumer gets the order over a WebSocket, and the queue is empty.
internal class T03ReceiveFromQueue : ITransportTypeTestCase
{
    public int TestCaseId => 3;

    public string LogicalName => "orders";

    public string SubscriptionName => "billing";

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Queue;

    public OrderPlaced? SentMessage => null;

    public string? ExistingMessageBody => """{"orderId":"order-001","quantity":2,"status":"New"}""";

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, string webSocketConnectionString)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new KeyValuePair<string, string?>("TransportType", "AmqpWebSockets")])
            .Build();
        builder.AddNamespace()
            .Bind(configuration)
            .Configure(
                options =>
                {
                    options.ConnectionString = webSocketConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            LogicalName,
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = scope.GetQueueName(LogicalName));
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
    }
}
