using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Options;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Registers an extra consumer processor whose first StartAsync call throws and whose second one succeeds, starts the
// host, starts the hosted services again, and sends one order directly to the queue.
// Expect: The first start throws InvalidOperationException, the second start succeeds, the queue consumer receives the
// order once, and the queue is empty afterwards.
internal class T13StartedAgainAfterFailedStartup : ILifecycleTestCase
{
    public int TestCaseId => 13;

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
            .Returns(
                Task.FromException(new InvalidOperationException("Consumer failed to start.")),
                Task.CompletedTask
            );
        builder.Services.AddSingleton(processor);
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => driver.StartHostAsync(cancellationToken));
        await driver.StartHostedServicesAsync(cancellationToken);
        await driver.SendDirectlyAsync(new OrderPlaced("order-001", 1, OrderStatus.New), cancellationToken);
    }
}
