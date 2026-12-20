using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Starts the host and then starts the hosted services again, stops the host and then stops the hosted services again,
// then sends one order through the sender.
// Expect: The repeated start and stop calls have no effect, the queue is provisioned once, the send returns Sent, and
// the order isn't consumed and stays in the queue.
internal class T02StartedAndStoppedTwice : ILifecycleTestCase
{
    public int TestCaseId => 2;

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
        await driver.StartHostedServicesAsync(cancellationToken);
        await driver.StopHostAsync(cancellationToken);
        await driver.StopHostedServicesAsync(cancellationToken);
        await driver.SendThroughSenderAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
