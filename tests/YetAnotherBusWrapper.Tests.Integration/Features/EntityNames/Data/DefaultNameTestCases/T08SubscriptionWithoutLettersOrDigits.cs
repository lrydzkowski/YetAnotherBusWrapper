using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityNames.Data.DefaultNameTestCases;

// Registers a queue that is created on startup and deleted on shutdown, and a topic with subscription "___", which has
// no letters or digits.
// Expect: Host start fails with OptionsValidationException saying that the logical name used as SubscriptionName must
// start and end with a letter or digit, and no entity is created or deleted.
internal class T08SubscriptionWithoutLettersOrDigits : IDefaultEntityNamesTestCase
{
    public int TestCaseId => 8;

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    options.ConnectionString = scope.ConnectionString;
                    options.AdministrationConnectionString = scope.AdministrationConnectionString;
                }
            );
        builder.AddQueue<OrderPlaced>(
            scope.GetQueueName("orders"),
            queue => queue.Options.Configure(
                options =>
                {
                    options.CreateOnStartup = true;
                    options.DeleteOnShutdown = true;
                }
            )
        );
        builder.AddTopic<OrderPlaced>(
            scope.GetTopicName("order-events"),
            topic => topic.AddSubscription<RecordingConsumer<OrderPlaced>>("___")
        );
    }

    public IReadOnlyList<DefaultEntityNamesOrder> GetConsumedOrders(TestCaseScope scope)
    {
        return [];
    }
}
