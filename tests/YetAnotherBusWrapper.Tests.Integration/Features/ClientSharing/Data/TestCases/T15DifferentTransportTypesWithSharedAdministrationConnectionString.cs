using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with different connection strings but the same administration connection string, where
// only the topic uses AmqpWebSockets, and does not send messages.
// Expect: the host starts and stops without an exception because the registrations share only an administration client.
internal class T15DifferentTransportTypesWithSharedAdministrationConnectionString : IClientSharingTestCase
{
    public int TestCaseId => 15;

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
        options.ConnectionString =
            "Endpoint=sb://other-namespace.servicebus.windows.net/;SharedAccessKeyName=name;SharedAccessKey=key";
        options.TransportType = ServiceBusTransportType.AmqpWebSockets;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
