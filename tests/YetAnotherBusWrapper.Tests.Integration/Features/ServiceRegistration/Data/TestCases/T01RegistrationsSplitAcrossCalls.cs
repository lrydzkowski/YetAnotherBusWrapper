using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ServiceRegistration.Data.TestCases;

// Registers the default namespace and queue 'orders' with a queue consumer in the first AddYetAnotherBusWrapper call
// and topic 'reports' with an 'audit' subscription in the second call, all with CreateOnStartup, then sends one order
// and one report.
// Expect: one hosted service registration, the queue, topic and subscription are created, both messages are delivered
// and nothing remains in the queue or subscription.
internal class T01RegistrationsSplitAcrossCalls : IServiceRegistrationTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public string TopicLogicalName => "reports";

    public bool QueueExistsBeforeStart => false;

    public IReadOnlyList<OrderPlaced> Orders => [new("order-001", 2, OrderStatus.New)];

    public IReadOnlyList<ReportGenerated> Reports => [new(1, "report-001")];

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
        builder.AddTopic<ReportGenerated>(
            TopicLogicalName,
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = entities.TopicName;
                        options.CreateOnStartup = true;
                    }
                );
                topic.AddSubscription<RecordingConsumer<ReportGenerated>>(
                    "audit",
                    subscription => subscription.Options.Configure(
                        options =>
                        {
                            options.SubscriptionName = "audit";
                            options.CreateOnStartup = true;
                        }
                    )
                );
            }
        );
    }
}
