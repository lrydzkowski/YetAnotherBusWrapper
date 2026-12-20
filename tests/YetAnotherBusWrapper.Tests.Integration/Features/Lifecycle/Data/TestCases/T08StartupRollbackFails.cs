using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Registers an extra consumer processor whose StartAsync and StopAsync both throw, then starts the host.
// Expect: Starting the host throws the original InvalidOperationException "Consumer failed to start.", the failed
// rollback is logged as an error, and no message is sent or left in the queue.
internal class T08StartupRollbackFails : ILifecycleTestCase
{
    public int TestCaseId => 8;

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
        processor.StopAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("Consumer failed to stop.")));
        builder.Services.AddSingleton(processor);
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await driver.StartHostAsync(cancellationToken);
    }
}
