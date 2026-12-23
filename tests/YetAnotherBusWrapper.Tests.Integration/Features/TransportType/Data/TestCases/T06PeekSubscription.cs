using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.HealthChecks;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.Models;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType.Data.TestCases;

// Registers a topic with AmqpWebSockets and a subscription with a Peek health check on an endpoint that accepts only
// WebSockets. Hosted services are disabled, so only the health check opens a connection.
// Expect: the health check of the subscription reports Healthy over a WebSocket.
internal class T06PeekSubscription : ITransportTypeTestCase
{
    public int TestCaseId => 6;

    public string LogicalName => "orders";

    public string SubscriptionName => "billing";

    public ConsumerEntityKind EntityKind => ConsumerEntityKind.Subscription;

    public OrderPlaced? SentMessage => null;

    public string? ExistingMessageBody => null;

    public void Configure(YetAnotherBusWrapperBuilder builder, TestCaseScope scope, string webSocketConnectionString)
    {
        builder.DisableHostedServices();
        builder.AddTopic<OrderPlaced>(LogicalName)
            .Configure(
                options =>
                {
                    options.ConnectionString = webSocketConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                    options.TopicName = scope.GetTopicName(LogicalName);
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
        builder.AddTopicConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(SubscriptionName)
            .Configure(
                options =>
                {
                    options.SubscriptionName = SubscriptionName;
                    options.HealthCheck = HealthCheckKind.Peek;
                }
            );
    }
}
