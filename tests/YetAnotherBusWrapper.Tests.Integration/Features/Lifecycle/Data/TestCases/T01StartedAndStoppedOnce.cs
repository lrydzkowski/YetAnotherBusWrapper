using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Starts and stops the host once, then sends one order through the sender.
// Expect: The send returns Sent, the order isn't consumed and stays in the queue, and the queue is provisioned once.
internal class T01StartedAndStoppedOnce : ILifecycleTestCase
{
    public int TestCaseId => 1;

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
        await driver.SendThroughSenderAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
