using Azure.Core;
using Azure.Messaging.ServiceBus;
using NSubstitute;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.TestCases;

// Registers a queue and a topic with separate credentials but the same namespace and administration credential
// instance, where only the topic uses AmqpWebSockets.
// Expect: the host starts and stops without an exception because the registrations share only an administration client.
internal class T12DifferentTransportTypesWithSharedAdministrationCredential : IClientSharingTestCase
{
    private const string FullyQualifiedNamespace = "client-sharing.invalid";

    private readonly TokenCredential _administrationCredential = Substitute.For<TokenCredential>();

    public int TestCaseId => 12;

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
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = Substitute.For<TokenCredential>();
        options.AdministrationCredential = _administrationCredential;
    }

    public void ConfigureTopic(TopicOptions options)
    {
        options.ConnectionString = null;
        options.AdministrationConnectionString = null;
        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
        options.Credential = Substitute.For<TokenCredential>();
        options.AdministrationCredential = _administrationCredential;
        options.TransportType = ServiceBusTransportType.AmqpWebSockets;
    }

    public void ConfigureSubscription(string subscriptionName, SubscriptionOptions options)
    {
    }
}
