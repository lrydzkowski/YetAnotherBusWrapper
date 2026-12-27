using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.SlowConnectionTestCases;

// Consumes one order from a queue that is deleted on shutdown, then stops and disposes the host while the broker's
// responses arrive late. The second concurrent call keeps waiting for a message, so the receiver has unused credit.
// Expect: The receiver closes before the queue is deleted, so stopping and disposing the host throws nothing.
internal class T01QueueDeletedOnShutdown : ISlowConnectionTestCase
{
    public int TestCaseId => 1;

    public TimeSpan ResponseDelayDuringShutdown => TimeSpan.FromMilliseconds(500);

    public OrderPlaced Order => new("order-001", 1, OrderStatus.New);

    public void RegisterEntity(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddQueue<OrderPlaced>(
            "orders",
            queue =>
            {
                queue.Options.Configure(
                    options =>
                    {
                        options.QueueName = scope.GetQueueName("orders");
                        options.CreateOnStartup = true;
                        options.DeleteOnShutdown = true;
                    }
                );
                queue.AddConsumer<RecordingConsumer<OrderPlaced>>()
                    .Configure(options => options.MaxConcurrentCalls = 2);
            }
        );
    }
}
