using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers the default namespace and pre-created queue 'orders' with CreateOnStartup and a queue consumer in the first
// AddYetAnotherBusWrapper call and calls DisableHostedServices in the second call, then sends one order.
// Expect: no hosted service registration, no provisioning logs, only the pre-created queue exists, the send returns
// Sent and the order stays in the queue.
internal class T02DisableHostedServicesInSecondCall : IServiceRegistrationTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "reports";

    public bool QueueExistsBeforeStart => true;

    public IReadOnlyList<OrderPlaced> Orders => [new("order-001", 2, OrderStatus.New)];

    public IReadOnlyList<ReportGenerated> Reports => [];

    public void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = entities.ConnectionString;
                    options.AdministrationConnectionString = entities.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            QueueLogicalName,
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = entities.QueueName;
                        options.CreateOnStartup = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
    }

    public void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.DisableHostedServices();
    }
}
