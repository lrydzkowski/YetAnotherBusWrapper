using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Namespaces.Data.TestCases;

// Registers a send-only queue in the default namespace, whose connection string is bound from configuration. After the
// host starts, the configuration is reloaded with another connection string, and one order is sent.
// Expect: the order is sent through the connection string read at startup, so only the first endpoint accepts a
// WebSocket.
internal class T07ConnectionChangedAfterStart : INamespacesTestCase
{
    private readonly IConfigurationRoot _configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
    private string? _changedConnectionString;

    public int TestCaseId => 7;

    public IReadOnlyList<string> ExistingQueues => ["orders"];

    public IReadOnlyList<NamespacesOrder> Orders =>
    [
        new("orders", new OrderPlaced("order-001", 1, OrderStatus.New), 0)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, NamespacesContext context)
    {
        _configuration["ConnectionString"] = context.FirstWebSocketConnectionString;
        _changedConnectionString = context.SecondWebSocketConnectionString;
        builder.AddNamespace()
            .Bind(_configuration)
            .Configure(
                options =>
                {
                    options.AdministrationConnectionString = context.Scope.AdministrationConnectionString;
                    options.TransportType = ServiceBusTransportType.AmqpWebSockets;
                }
            );
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue => queue.Options.Configure(options => options.QueueName = context.Scope.GetQueueName("orders"))
        );
    }

    public void ChangeSettingsAfterStart()
    {
        _configuration["ConnectionString"] = _changedConnectionString;
        _configuration.Reload();
    }
}
