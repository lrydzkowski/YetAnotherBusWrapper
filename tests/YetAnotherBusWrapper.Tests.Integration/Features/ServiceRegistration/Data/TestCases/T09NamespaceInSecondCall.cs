using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers queue 'orders' and its consumer in the first AddYetAnotherBusWrapper call and the default namespace in the
// second, then sends one order.
// Expect: the order is sent and consumed through the namespace, and the queue is empty.
internal class T09NamespaceInSecondCall : IServiceRegistrationTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "order-events";

    public bool QueueExistsBeforeStart => true;

    public IReadOnlyList<OrderPlaced> Orders => [new("order-001", 2, OrderStatus.New)];

    public IReadOnlyList<ReportGenerated> Reports => [];

    public void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddQueue<OrderPlaced>(
            QueueLogicalName,
            queue =>
            {
                queue.Options.Configure(options => options.QueueName = entities.QueueName);
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
    }

    public void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        builder.AddNamespace().Configure(options => options.ConnectionString = entities.ConnectionString);
    }
}
