using Azure.Messaging.ServiceBus;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic on the same connection string with different transport types and disables hosted
// services, then sends one report and one order.
// Expect: the host starts, but both SendAsync calls throw InvalidOperationException about the different transport
// types, and nothing is delivered.
internal class T10DifferentTransportTypesWithHostedServicesDisabled : IClientSharingTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "reports";

    public string TopicLogicalName => "orders";

    public IReadOnlyList<string> SubscriptionNames => ["subscription-01"];

    public ReportGenerated? QueueMessage => new(1, "report-1");

    public OrderPlaced? TopicMessage => new("order-001", 2, OrderStatus.New);

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
        builder.DisableHostedServices();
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
