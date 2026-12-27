using Microsoft.Extensions.Hosting;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Emulator;
using YetAnotherBusWrapper.Tests.Integration.Common.Host;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;
using YetAnotherBusWrapper.Tests.Integration.Common.TestCollections;

namespace YetAnotherBusWrapper.Tests.Integration.Features.AdministrationAuthentication;

[Collection(EmulatorTestCollection1.CollectionName)]
public class AdministrationConnectionStringTests
{
    private const string Feature = "administration-connection-string";
    private const string LogicalName = "orders";

    private readonly ServiceBusEmulatorFixture _emulator;

    public AdministrationConnectionStringTests(ServiceBusEmulatorFixture emulator)
    {
        _emulator = emulator;
    }

    [Fact]
    public async Task ConnectionString_ShouldBeUsedToProvisionQueueWhenAdministrationConnectionStringIsNotSet()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        await using TestCaseScope scope = new(_emulator, Feature, 1);
        string queueName = scope.GetQueueName(LogicalName);
        using IHost host = BuildHost(scope, queueName);

        await host.StartAsync(cancellationToken);

        Assert.Equal([queueName], await scope.GetQueueNamesAsync(cancellationToken));
        await host.StopAsync(cancellationToken);
    }

    private static IHost BuildHost(TestCaseScope scope, string queueName)
    {
        return TestHostBuilder.Build(
            scope.Logs,
            services => services.AddYetAnotherBusWrapper(
                builder =>
                {
                    builder.AddNamespace().Configure(options => ConfigureNamespace(options, scope));
                    builder.AddQueue<OrderPlaced>(
                        LogicalName,
                        queue => queue.Options.Configure(options => options.QueueName = queueName)
                    );
                }
            )
        );
    }

    private static void ConfigureNamespace(NamespaceOptions options, TestCaseScope scope)
    {
        options.ConnectionString = scope.AdministrationConnectionString;
        options.CreateOnStartup = true;
        options.FailStartupOnProvisioningError = true;
    }
}
