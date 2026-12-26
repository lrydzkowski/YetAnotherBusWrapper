using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Starts the host, disposes its hosted services, starts them again, and sends one order directly to the queue.
// Expect: The second start does nothing and doesn't throw, so the queue is provisioned only once and the order isn't
// consumed and stays in the queue.
internal class T14StartedAfterDispose : ILifecycleTestCase
{
    public int TestCaseId => 14;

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
        await driver.DisposeHostedServicesAsync();
        await driver.StartHostedServicesAsync(cancellationToken);
        await driver.SendDirectlyAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
