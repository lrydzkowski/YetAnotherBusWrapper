using System.Net.WebSockets;
using Azure.Core;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.TransportType;

public class CredentialTransportTypeTests
{
    private const string LogicalName = "orders";

    [Fact]
    public async Task TransportType_ShouldApplyToQueueInNamespaceWithCredential()
    {
        await AssertSendUsesWebSocketAsync(
            builder => builder.AddQueue<OrderPlaced>(LogicalName),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task TransportType_ShouldApplyToTopicInNamespaceWithCredential()
    {
        await AssertSendUsesWebSocketAsync(
            builder => builder.AddTopic<OrderPlaced>(LogicalName),
            TestContext.Current.CancellationToken
        );
    }

    private static async Task AssertSendUsesWebSocketAsync(
        Action<YetAnotherBusWrapperBuilder> addEntity,
        CancellationToken cancellationToken
    )
    {
        using IHost host = BuildHost(addEntity);
        await host.StartAsync(cancellationToken);
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();

        await Assert.ThrowsAsync<WebSocketException>(
            () => sender.SendAsync(new OrderPlaced("order-001", 2, OrderStatus.New), cancellationToken)
        );

        await host.StopAsync(cancellationToken);
    }

    private static IHost BuildHost(Action<YetAnotherBusWrapperBuilder> addEntity)
    {
        return TestHostBuilder.Build(
            new LogCollector(),
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(ConfigureUnreachableNamespace);
                    addEntity(builder);
                }
            )
        );
    }

    private static void ConfigureUnreachableNamespace(NamespaceOptions options)
    {
        options.FullyQualifiedNamespace = "transport-type.invalid";
        options.Credential = Substitute.For<TokenCredential>();
        options.TransportType = ServiceBusTransportType.AmqpWebSockets;
        options.ClientRetry.MaxRetries = 0;
    }
}
