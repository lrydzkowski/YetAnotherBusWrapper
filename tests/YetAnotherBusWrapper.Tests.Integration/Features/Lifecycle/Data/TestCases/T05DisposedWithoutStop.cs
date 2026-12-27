using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Starts the host, disposes it without stopping it, then sends one order directly to the queue.
// Expect: Disposing stops the consumer without an exception, the order isn't consumed and stays in the queue.
internal class T05DisposedWithoutStop : ILifecycleTestCase
{
    public int TestCaseId => 5;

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
        await driver.DisposeHostAsync();
        await driver.SendDirectlyAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
