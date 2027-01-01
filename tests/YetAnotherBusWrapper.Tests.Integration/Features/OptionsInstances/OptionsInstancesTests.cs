using System.Diagnostics.CodeAnalysis;
using Azure.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Serialization;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.OptionsInstances;

public class OptionsInstancesTests
{
    private const string LogicalName = "orders";
    private const string NamespaceSectionName = "Namespace";
    private const string CredentialError = "The credential can't get a token.";
    private const string SerializerError = "The serializer can't serialize the message.";

    private static readonly OrderPlaced Message = new("order-001", 2, OrderStatus.New);

    private readonly IConfigurationRoot _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                [$"{NamespaceSectionName}:FullyQualifiedNamespace"] = "options-instances.invalid",
                [$"{LogicalName}:QueueName"] = LogicalName
            }
        )
        .Build();

    private readonly List<TokenCredential> _credentials = [];
    private readonly List<IMessageSerializer> _serializers = [];

    [Fact]
    public async Task Credential_ShouldBeTheInstanceCreatedAtStartup()
    {
        using IHost host = BuildHost();
        await host.StartAsync(TestContext.Current.CancellationToken);

        await AssertHealthCheckUsesOnlyCredentialAsync(host);
    }

    [Fact]
    public async Task Credential_ShouldBeTheInstanceCreatedAtStartupAfterReload()
    {
        using IHost host = BuildHost();
        await host.StartAsync(TestContext.Current.CancellationToken);

        _configuration.Reload();

        await AssertHealthCheckUsesOnlyCredentialAsync(host);
    }

    [Fact]
    public async Task Serializer_ShouldBeTheInstanceCreatedAtStartup()
    {
        using IHost host = BuildHost();
        await host.StartAsync(TestContext.Current.CancellationToken);

        await AssertSendUsesOnlySerializerAsync(host);
    }

    [Fact]
    public async Task Serializer_ShouldBeTheInstanceCreatedAtStartupAfterReload()
    {
        using IHost host = BuildHost();
        await host.StartAsync(TestContext.Current.CancellationToken);

        _configuration.Reload();

        await AssertSendUsesOnlySerializerAsync(host);
    }

    [Fact]
    public async Task Options_ShouldBeCreatedOnceOnFirstUseWhenHostedServicesAreDisabled()
    {
        using IHost host = BuildHost(builder => builder.DisableHostedServices());

        Assert.Empty(_serializers);
        await AssertSendUsesOnlySerializerAsync(host);
        Assert.Empty(_credentials);
        await AssertHealthCheckUsesOnlyCredentialAsync(host);
        Assert.Single(_serializers);
    }

    [Fact]
    public async Task Options_ShouldBeValidatedOnFirstUseWhenHostedServicesAreDisabled()
    {
        _configuration[$"{LogicalName}:MaxDeliveryCount"] = "0";
        using IHost host = BuildHost(builder => builder.DisableHostedServices());

        OptionsValidationException exception =
            await Assert.ThrowsAsync<OptionsValidationException>(() => SendAsync(host));

        string failure = Assert.Single(exception.Failures);
        Assert.StartsWith("Queue 'orders' has MaxDeliveryCount 0", failure);
    }

    [Fact]
    public async Task Options_ShouldBeCreatedAgainOnNextUseWhenCallbackFailed()
    {
        int callbackRuns = 0;
        using IHost host = BuildHost(
            builder =>
            {
                builder.DisableHostedServices();
                builder.Services.Configure<QueueOptions>(
                    LogicalName,
                    _ =>
                    {
                        callbackRuns++;
                        if (callbackRuns == 1)
                        {
                            throw new TimeoutException("The value isn't available yet.");
                        }
                    }
                );
            }
        );

        await Assert.ThrowsAsync<TimeoutException>(() => SendAsync(host));
        InvalidOperationException exception =
            await Assert.ThrowsAsync<InvalidOperationException>(() => SendAsync(host));

        Assert.Equal(SerializerError, exception.Message);
        Assert.Equal(2, callbackRuns);
    }

    [Fact]
    public void OptionsMonitor_ShouldReturnDefaultEntityNamesBeforeLibraryUsesOptions()
    {
        using IHost host = TestHostBuilder.Build(
            new LogCollector(),
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddQueue<OrderPlaced>(LogicalName);
                    builder.AddTopic<OrderPlaced>(
                        "order-events",
                        topic => topic.AddSubscription<RecordingConsumer<OrderPlaced>>("billing")
                    );
                }
            )
        );

        Assert.Equal(LogicalName, GetOptions<QueueOptions>(host, LogicalName).QueueName);
        Assert.Equal("order-events", GetOptions<TopicOptions>(host, "order-events").TopicName);
        Assert.Equal("billing", GetOptions<SubscriptionOptions>(host, "order-events/billing").SubscriptionName);
    }

    private static TOptions GetOptions<TOptions>(IHost host, string name)
    {
        return host.Services.GetRequiredService<IOptionsMonitor<TOptions>>().Get(name);
    }

    private async Task AssertHealthCheckUsesOnlyCredentialAsync(IHost host)
    {
        HealthReport report = await host.Services.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(TestContext.Current.CancellationToken);

        HealthReportEntry entry = Assert.Single(report.Entries).Value;
        Assert.Equal(CredentialError, entry.Description);
        TokenCredential credential = Assert.Single(_credentials);
        await credential.Received(1).GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>());
    }

    private async Task AssertSendUsesOnlySerializerAsync(IHost host)
    {
        InvalidOperationException exception =
            await Assert.ThrowsAsync<InvalidOperationException>(() => SendAsync(host));

        Assert.Equal(SerializerError, exception.Message);
        Assert.Single(_serializers).Received(1).Serialize(Message);
    }

    private static Task<SendResult> SendAsync(IHost host)
    {
        return host.Services.GetRequiredService<IMessageSender<OrderPlaced>>()
            .SendAsync(Message, cancellationToken: TestContext.Current.CancellationToken);
    }

    private IHost BuildHost(Action<YetAnotherBusWrapperBuilder>? configure = null)
    {
        return TestHostBuilder.Build(
            new LogCollector(),
            services =>
            {
                services.AddHealthChecks().AddYetAnotherBusWrapper();
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace()
                            .Bind(_configuration.GetSection(NamespaceSectionName))
                            .Configure(options => options.Credential = CreateCredential());
                        builder.AddQueue<OrderPlaced>(
                            LogicalName,
                            queue => queue.Options.Bind(_configuration.GetSection(LogicalName))
                                .Configure(options => options.MessageSerializer = CreateSerializer())
                        );
                        configure?.Invoke(builder);
                    }
                );
            }
        );
    }

    [SuppressMessage(
        "Reliability",
        "CA2012:Use ValueTasks correctly",
        Justification = "NSubstitute configures the returned ValueTask, so the call is not awaited."
    )]
    private TokenCredential CreateCredential()
    {
        TokenCredential credential = Substitute.For<TokenCredential>();
        credential.GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException(CredentialError));
        _credentials.Add(credential);

        return credential;
    }

    private IMessageSerializer CreateSerializer()
    {
        IMessageSerializer serializer = Substitute.For<IMessageSerializer>();
        serializer.Serialize(Arg.Any<OrderPlaced>()).Throws(new InvalidOperationException(SerializerError));
        _serializers.Add(serializer);

        return serializer;
    }
}
