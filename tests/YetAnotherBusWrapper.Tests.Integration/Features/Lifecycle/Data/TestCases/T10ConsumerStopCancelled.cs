using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Registers an extra consumer processor whose StopAsync returns a cancelled task, then starts and stops the host.
// Expect: Stopping the host throws TaskCanceledException instead of an AggregateException, and no message is sent or
// left in the queue.
internal class T10ConsumerStopCancelled : ILifecycleTestCase
{
    public int TestCaseId => 10;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
        IConsumerProcessor processor = Substitute.For<IConsumerProcessor>();
        processor.StopAsync(Arg.Any<CancellationToken>()).Returns(Task.FromCanceled(new CancellationToken(true)));
        builder.Services.AddSingleton(processor);
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await driver.StartHostAsync(cancellationToken);
        await driver.StopHostAsync(cancellationToken);
    }
}
