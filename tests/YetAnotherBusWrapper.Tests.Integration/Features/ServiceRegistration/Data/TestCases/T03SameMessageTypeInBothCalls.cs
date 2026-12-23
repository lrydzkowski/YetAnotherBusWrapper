using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers OrderPlaced for queue 'orders' in the first AddYetAnotherBusWrapper call and for queue 'orders-copy' in the
// second call, both with CreateOnStartup. The second call also registers a consumer for each queue by name.
// Expect: one hosted service registration, the host starts, and both queues are created.
internal class T03SameMessageTypeInBothCalls : IServiceRegistrationTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "reports";

    public bool QueueExistsBeforeStart => false;

    public IReadOnlyList<OrderPlaced> Orders => [];

    public IReadOnlyList<ReportGenerated> Reports => [];

    public void ConfigureFirstCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        AddQueue(builder, entities, QueueLogicalName, entities.QueueName);
    }

    public void ConfigureSecondCall(YetAnotherBusWrapperBuilder builder, ServiceRegistrationEntities entities)
    {
        AddQueue(builder, entities, "orders-copy", $"{entities.QueueName}-copy");
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>(QueueLogicalName);
        builder.AddQueueConsumer<RecordingConsumer<OrderPlaced>, OrderPlaced>("orders-copy");
    }

    private static void AddQueue(
        YetAnotherBusWrapperBuilder builder,
        ServiceRegistrationEntities entities,
        string logicalName,
        string queueName
    )
    {
        builder.AddQueue<OrderPlaced>(logicalName)
            .Configure(
                options =>
                {
                    options.ConnectionString = entities.ConnectionString;
                    options.AdministrationConnectionString = entities.AdministrationConnectionString;
                    options.QueueName = queueName;
                    options.CreateOnStartup = true;
                }
            );
    }
}
