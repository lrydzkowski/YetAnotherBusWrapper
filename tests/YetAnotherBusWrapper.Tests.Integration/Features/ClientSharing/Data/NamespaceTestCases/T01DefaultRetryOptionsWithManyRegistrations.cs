using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue, a topic and ten subscriptions in the default namespace with default client retry options, then
// sends one report and one order.
// Expect: the host starts, both sends return Sent, the queue consumer gets one delivery and the ten subscriptions get
// ten deliveries, and the queue, topic and subscriptions are created.
internal class T01DefaultRetryOptionsWithManyRegistrations : INamespaceClientSharingTestCase
{
    public int TestCaseId => 1;

    public string QueueNamespaceName => NamespaceNames.Default;

    public string TopicNamespaceName => NamespaceNames.Default;

    public IReadOnlyList<string> SubscriptionNames =>
    [
        "subscription-01",
        "subscription-02",
        "subscription-03",
        "subscription-04",
        "subscription-05",
        "subscription-06",
        "subscription-07",
        "subscription-08",
        "subscription-09",
        "subscription-10"
    ];

    public ReportGenerated? QueueMessage => new(1, "report-1");

    public OrderPlaced? TopicMessage => new("order-001", 2, OrderStatus.New);

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace().Configure(scope.ConfigureNamespace);
        builder.AddQueue<ReportGenerated>(
            "reports",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("reports");
                        options.CreateOnStartup = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<ReportGenerated>>();
            }
        );
        builder.AddTopic<OrderPlaced>(
            "orders",
            topic =>
            {
                topic.Options.Configure(
                    options =>
                    {
                        options.TopicName = scope.GetTopicName("orders");
                        options.CreateOnStartup = true;
                    }
                );
                foreach (string subscriptionName in SubscriptionNames)
                {
                    topic.AddSubscription<RecordingConsumer<OrderPlaced>>(
                        subscriptionName,
                        subscription => subscription.Options.Configure(
                            options =>
                            {
                                options.SubscriptionName = subscriptionName;
                                options.CreateOnStartup = true;
                            }
                        )
                    );
                }
            }
        );
    }
}
