using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic on the same connection string, where only the topic uses AmqpWebSockets.
// Expect: host start throws InvalidOperationException saying transport types differ between queue 'reports' and topic
// 'orders', which use the same connection string.
internal class T09DifferentTransportTypes : IClientSharingTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public IReadOnlyList<string> SubscriptionNames => [];

    public ReportGenerated? QueueMessage => null;

    public OrderPlaced? TopicMessage => null;

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
    }

    public void ConfigureQueue(QueueOptions options)
    {
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.TransportType = ServiceBusTransportType.AmqpWebSockets;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
