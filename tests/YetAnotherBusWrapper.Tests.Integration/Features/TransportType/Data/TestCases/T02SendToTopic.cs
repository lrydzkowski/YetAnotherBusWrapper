using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers the default namespace, whose TransportType is bound from configuration as AmqpWebSockets, on an endpoint
// that accepts only WebSockets and a topic that uses it, then sends one order.
// Expect: the send returns Sent over a WebSocket, and the subscription holds one message.
internal class T02SendToTopic : ITransportTypeTestCase
{
    public int TestCaseId => 2;

    public string LogicalName => "orders";

    public string SubscriptionName => "billing";

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public OrderPlaced? SentMessage => new("order-001", 2, OrderStatus.New);

    public string? ExistingMessageBody => null;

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
        builder.AddTopic<OrderPlaced>(
            LogicalName,
            topic => topic.Options.Configure(options => options.TopicName = scope.GetTopicName(LogicalName))
        );
    }
}
