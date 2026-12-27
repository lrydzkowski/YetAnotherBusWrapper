using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Starts and stops the host, starts the hosted services again, then sends one order through the sender.
// Expect: The queue is provisioned on each start, the restarted consumer receives the order, and the queue is empty
// afterwards.
internal class T04RestartedAfterStop : ILifecycleTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await driver.StartHostAsync(cancellationToken);
        await driver.StopHostAsync(cancellationToken);
        await driver.StartHostedServicesAsync(cancellationToken);
        await driver.SendThroughSenderAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
