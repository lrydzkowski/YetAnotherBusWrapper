using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers the default namespace and OrderPlaced for queue 'orders' in the first AddYetAnotherBusWrapper call and for
// queue 'orders-copy' in the second call. Both queues have a consumer and CreateOnStartup.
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
        builder.AddQueue<OrderPlaced>(
            "orders-copy",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = $"{entities.QueueName}-copy";
                        options.CreateOnStartup = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>();
            }
        );
    }
}
