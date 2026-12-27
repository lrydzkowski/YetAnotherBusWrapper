using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsReload;

public class InvalidNamespaceAfterReloadTests
{
    private const string LogicalName = "orders";
    private const string EnabledKey = $"{LogicalName}:{nameof(QueueOptions.Enabled)}";

    [Fact]
    public async Task Send_ShouldFailWhenNamespaceWithoutAuthenticationIsNotValidated()
    {
        await AssertSendFailsAfterQueueIsDisabledAsync(_ => { }, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Send_ShouldFailWhenNamespaceWithoutCredentialIsNotValidated()
    {
        await AssertSendFailsAfterQueueIsDisabledAsync(
            options => options.FullyQualifiedNamespace = "options-reload.invalid",
            TestContext.Current.CancellationToken
        );
    }

    private static async Task AssertSendFailsAfterQueueIsDisabledAsync(
        Action<NamespaceOptions> configureNamespace,
        CancellationToken cancellationToken
    )
    {
        IConfigurationRoot configuration = BuildConfiguration();
        using IHost host = BuildHost(configuration, configureNamespace);
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        await ReadQueueOptionsAsync(sender, cancellationToken);
        DisableQueue(configuration);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => sender.SendAsync(
                new OrderPlaced("order-001", 2, OrderStatus.New),
                cancellationToken: cancellationToken
            )
        );

        Assert.Equal(
            "Namespace options set neither ConnectionString nor FullyQualifiedNamespace with Credential. "
            + "Options validation should have rejected them.",
            exception.Message
        );
    }

    private static async Task ReadQueueOptionsAsync(
        IMessageSender<OrderPlaced> sender,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyCollection<OrderPlaced> noMessages = [];

        SendResult result = await sender.SendAsync(noMessages, cancellationToken: cancellationToken);

        Assert.Equal(SendStatus.Sent, result.Status);
    }

    private static void DisableQueue(IConfigurationRoot configuration)
    {
        configuration[EnabledKey] = "false";
        configuration.Reload();
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [EnabledKey] = "true" })
            .Build();
    }

    private static IHost BuildHost(IConfiguration configuration, Action<NamespaceOptions> configureNamespace)
    {
        return TestHostBuilder.Build(
            new LogCollector(),
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(configureNamespace);
                    builder.AddQueue<OrderPlaced>(
                        LogicalName,
                        queue => queue.Options.Bind(configuration.GetSection(LogicalName))
                    );
                }
            )
        );
    }
}
