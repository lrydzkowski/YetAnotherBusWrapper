using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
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
    public async Task Send_ShouldRejectNamespaceWithoutAuthenticationWhenReloadDisablesQueue()
    {
        await AssertSendFailsAfterQueueIsDisabledAsync(
            _ => { },
            "Default namespace requires ConnectionString, or FullyQualifiedNamespace with Credential.",
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Send_ShouldRejectNamespaceWithoutCredentialWhenReloadDisablesQueue()
    {
        await AssertSendFailsAfterQueueIsDisabledAsync(
            options => options.FullyQualifiedNamespace = "options-reload.invalid",
            "Default namespace requires Credential when FullyQualifiedNamespace is set.",
            TestContext.Current.CancellationToken
        );
    }

    private static async Task AssertSendFailsAfterQueueIsDisabledAsync(
        Action<NamespaceOptions> configureNamespace,
        string expectedFailure,
        CancellationToken cancellationToken
    )
    {
        IConfigurationRoot configuration = BuildConfiguration();
        using IHost host = BuildHost(configuration, configureNamespace);
        IMessageSender<OrderPlaced> sender = host.Services.GetRequiredService<IMessageSender<OrderPlaced>>();
        await ReadQueueOptionsAsync(sender, cancellationToken);
        DisableQueue(configuration);

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(
            () => sender.SendAsync(
                new OrderPlaced("order-001", 2, OrderStatus.New),
                cancellationToken: cancellationToken
            )
        );

        string failure = Assert.Single(exception.Failures);
        Assert.Equal(expectedFailure, failure);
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
