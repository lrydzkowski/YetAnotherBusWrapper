using Azure.Core;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Clients;
using YetAnotherBusWrapper.Connections;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Sending;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType;

public class CredentialTransportTypeTests
{
    private const string FullyQualifiedNamespace = "transport-type.invalid";
    private const string LogicalName = "orders";

    private readonly TokenCredential _credential = Substitute.For<TokenCredential>();

    [Fact]
    public async Task TransportType_ShouldApplyToQueueClientWithCredential()
    {
        await using ServiceProvider serviceProvider = BuildServiceProvider(
            builder => builder.AddQueue<OrderPlaced>(LogicalName)
                .Configure(
                    options =>
                    {
                        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
                        options.Credential = _credential;
                        options.QueueName = LogicalName;
                        options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                    }
                )
        );

        serviceProvider.GetRequiredService<ServiceBusSenderFactory>().CreateQueueSender(LogicalName);

        Assert.Equal(ServiceBusTransportType.AmqpWebSockets, GetExistingClient(serviceProvider).TransportType);
    }

    [Fact]
    public async Task TransportType_ShouldApplyToTopicClientWithCredential()
    {
        await using ServiceProvider serviceProvider = BuildServiceProvider(
            builder => builder.AddTopic<OrderPlaced>(LogicalName)
                .Configure(
                    options =>
                    {
                        options.FullyQualifiedNamespace = FullyQualifiedNamespace;
                        options.Credential = _credential;
                        options.TopicName = LogicalName;
                        options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                    }
                )
        );

        serviceProvider.GetRequiredService<ServiceBusSenderFactory>().CreateTopicSender(LogicalName);

        Assert.Equal(ServiceBusTransportType.AmqpWebSockets, GetExistingClient(serviceProvider).TransportType);
    }

    private static ServiceProvider BuildServiceProvider(Action<YetAnotherBusWrapperBuilder> configure)
    {
        return new ServiceCollection().AddLogging().AddYetAnotherBusWrapper(configure).BuildServiceProvider();
    }

    private ServiceBusClient GetExistingClient(ServiceProvider serviceProvider)
    {
        return serviceProvider.GetRequiredService<ServiceBusClientProvider>()
            .GetClient(
                new TokenCredentialConnection(FullyQualifiedNamespace, _credential),
                new ClientRetryOptions(),
                ServiceBusTransportType.AmqpTcp
            );
    }
}
