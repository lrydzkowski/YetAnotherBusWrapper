using System.Diagnostics.CodeAnalysis;
using Azure.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Logging;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationAuthentication;

public class AdministrationCredentialTests
{
    private const string LogicalName = "orders";
    private const string AdministrationCredentialError = "The administration credential can't get a token.";
    private const string RuntimeCredentialError = "The runtime credential can't get a token.";

    private readonly TokenCredential _administrationCredential = CreateFailingCredential(AdministrationCredentialError);
    private readonly LogCollector _logs = new();
    private readonly TokenCredential _runtimeCredential = CreateFailingCredential(RuntimeCredentialError);

    [Fact]
    public async Task AdministrationCredential_ShouldBeUsedToProvisionQueue()
    {
        await AssertProvisioningUsesAdministrationCredentialAsync(
            builder => builder.AddQueue<OrderPlaced>(LogicalName)
        );
    }

    [Fact]
    public async Task AdministrationCredential_ShouldBeUsedToProvisionTopic()
    {
        await AssertProvisioningUsesAdministrationCredentialAsync(
            builder => builder.AddTopic<OrderPlaced>(LogicalName)
        );
    }

    [Fact]
    public async Task AdministrationCredential_ShouldBeUsedToDeleteQueueOnShutdown()
    {
        using IHost host = BuildHost(
            builder => builder.AddQueue<OrderPlaced>(
                LogicalName,
                queue => queue.Options.Configure(options => options.DeleteOnShutdown = true)
            )
        );
        await host.StartAsync(TestContext.Current.CancellationToken);
        await AssertTokenRequestsAsync(_administrationCredential, 0);

        await host.StopAsync(TestContext.Current.CancellationToken);

        CapturedLogDto error = Assert.Single(_logs.GetLogs(), log => log.Level == nameof(LogLevel.Error));
        Assert.StartsWith("Failed to delete queue 'orders'", error.Message);
        await AssertOnlyAdministrationCredentialIsUsedAsync();
    }

    [Fact]
    public async Task AdministrationCredential_ShouldBeUsedToCheckQueueExistence()
    {
        await AssertHealthCheckUsesAdministrationCredentialAsync(
            builder => builder.AddQueue<OrderPlaced>(LogicalName)
        );
    }

    [Fact]
    public async Task AdministrationCredential_ShouldBeUsedToCheckTopicExistence()
    {
        await AssertHealthCheckUsesAdministrationCredentialAsync(
            builder => builder.AddTopic<OrderPlaced>(LogicalName)
        );
    }

    private async Task AssertProvisioningUsesAdministrationCredentialAsync(
        Action<YetAnotherBusWrapperBuilder> addEntity
    )
    {
        using IHost host = BuildHost(
            builder =>
            {
                builder.Services.Configure<NamespaceOptions>(NamespaceNames.Default, EnableProvisioning);
                addEntity(builder);
            }
        );

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => host.StartAsync(TestContext.Current.CancellationToken)
        );

        Assert.Equal(AdministrationCredentialError, exception.Message);
        await AssertOnlyAdministrationCredentialIsUsedAsync();
    }

    private async Task AssertHealthCheckUsesAdministrationCredentialAsync(
        Action<YetAnotherBusWrapperBuilder> addEntity
    )
    {
        using IHost host = BuildHost(addEntity);

        HealthReport report = await host.Services.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(TestContext.Current.CancellationToken);

        HealthReportEntry entry = Assert.Single(report.Entries).Value;
        Assert.Equal(HealthStatus.Unhealthy, entry.Status);
        Assert.Equal(AdministrationCredentialError, entry.Description);
        await AssertOnlyAdministrationCredentialIsUsedAsync();
    }

    private async Task AssertOnlyAdministrationCredentialIsUsedAsync()
    {
        await AssertTokenRequestsAsync(_administrationCredential, 1);
        await AssertTokenRequestsAsync(_runtimeCredential, 0);
    }

    private static async Task AssertTokenRequestsAsync(TokenCredential credential, int expectedCount)
    {
        await credential.Received(expectedCount)
            .GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>());
    }

    private IHost BuildHost(Action<YetAnotherBusWrapperBuilder> addEntity)
    {
        return TestHostBuilder.Build(
            _logs,
            services =>
            {
                services.AddHealthChecks().AddYetAnotherBusWrapper();
                services.AddYetAnotherBusWrapper(
                    builder =>
                    {
                        builder.AddNamespace().Configure(ConfigureNamespace);
                        addEntity(builder);
                    }
                );
            }
        );
    }

    private void ConfigureNamespace(NamespaceOptions options)
    {
        options.FullyQualifiedNamespace = "administration-credential.invalid";
        options.Credential = _runtimeCredential;
        options.AdministrationCredential = _administrationCredential;
        options.ClientRetry.MaxRetries = 0;
    }

    private static void EnableProvisioning(NamespaceOptions options)
    {
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }

    [SuppressMessage(
        "Reliability",
        "CA2012:Use ValueTasks correctly",
        Justification = "NSubstitute configures the returned ValueTask, so the call is not awaited."
    )]
    private static TokenCredential CreateFailingCredential(string error)
    {
        TokenCredential credential = Substitute.For<TokenCredential>();
        credential.GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException(error));

        return credential;
    }
}
