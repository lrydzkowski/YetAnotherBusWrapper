using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Starts the hosted services three times concurrently, stops them, then sends one order through the sender.
// Expect: The queue is provisioned once, no exception is thrown, the send returns Sent, and the order isn't consumed
// and stays in the queue.
internal class T03StartedConcurrently : ILifecycleTestCase
{
    public int TestCaseId => 3;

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
        await Task.WhenAll(
            driver.StartHostedServicesAsync(cancellationToken),
            driver.StartHostedServicesAsync(cancellationToken),
            driver.StartHostedServicesAsync(cancellationToken)
        );
        await driver.StopHostedServicesAsync(cancellationToken);
        await driver.SendThroughSenderAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
