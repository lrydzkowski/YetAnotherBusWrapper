using YetAnotherBusWrapper.Registration;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ClientSharing.Data.NamespaceTestCases;

// Registers a queue and a topic with one subscription in the default namespace with custom client retry options, then
// sends one report and one order.
// Expect: the host starts with the custom retry options on the namespace, both sends return Sent, and the queue and the
// subscription each get one delivery.
internal class T02CustomRetryOptions : INamespaceClientSharingTestCase
{
    public int TestCaseId => 2;

    public string QueueNamespaceName => NamespaceNames.Default;

    public string TopicNamespaceName => NamespaceNames.Default;

    public IReadOnlyList<string> SubscriptionNames => ["subscription-01"];

    public ReportGenerated? QueueMessage => new(1, "report-1");

    public OrderPlaced? TopicMessage => new("order-001", 2, OrderStatus.New);

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    scope.ConfigureNamespace(options);
                    options.ClientRetry.MaxRetries = 4;
                    options.ClientRetry.TryTimeout = TimeSpan.FromSeconds(20);
                    options.ClientRetry.MaxDelay = TimeSpan.FromSeconds(5);
                }
            );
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
