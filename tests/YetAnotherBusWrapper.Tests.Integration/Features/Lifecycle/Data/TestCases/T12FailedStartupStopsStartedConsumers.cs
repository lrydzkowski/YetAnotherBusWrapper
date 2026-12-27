using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Registers an extra consumer processor whose StartAsync throws after the queue consumer has started, starts the host,
// and then sends one order directly to the queue.
// Expect: Starting the host throws InvalidOperationException, the rollback stops the queue consumer without an error,
// and the order isn't consumed and stays in the queue.
internal class T12FailedStartupStopsStartedConsumers : ILifecycleTestCase
{
    public int TestCaseId => 12;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
        IConsumerProcessor processor = Substitute.For<IConsumerProcessor>();
        processor.StartAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("Consumer failed to start.")));
        builder.Services.AddSingleton(processor);
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => driver.StartHostAsync(cancellationToken));
        await driver.SendDirectlyAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
