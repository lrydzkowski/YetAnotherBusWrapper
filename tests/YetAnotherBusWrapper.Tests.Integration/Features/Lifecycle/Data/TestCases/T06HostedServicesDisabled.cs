using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Disables hosted services, starts the host, sends one order through the sender and stops the host.
// Expect: Nothing is provisioned and no consumer starts, the send returns Sent, and the order stays in the queue.
internal class T06HostedServicesDisabled : ILifecycleTestCase
{
    public int TestCaseId => 6;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
        builder.DisableHostedServices();
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await driver.StartHostAsync(cancellationToken);
        await driver.SendThroughSenderAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
        await driver.StopHostAsync(cancellationToken);
    }
}
