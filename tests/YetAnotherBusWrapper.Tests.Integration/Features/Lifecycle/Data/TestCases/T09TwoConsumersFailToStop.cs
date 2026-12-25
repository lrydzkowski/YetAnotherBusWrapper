using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using YetAnotherBusWrapper.Consuming;
using YetAnotherBusWrapper.Options;

namespace YetAnotherBusWrapper.Tests.Integration.Features.Lifecycle.Data.TestCases;

// Registers two extra consumer processors whose StopAsync throws, then starts and stops the host.
// Expect: Stopping the host throws an AggregateException with the errors of both consumers, and no message is sent or
// left in the queue.
internal class T09TwoConsumersFailToStop : ILifecycleTestCase
{
    public int TestCaseId => 9;

    public string QueueLogicalName => "orders";

    public bool QueueExistsBeforeStart => true;

    public void ConfigureQueue(QueueOptions options)
    {
        options.CreateOnStartup = true;
    }

    public void Configure(YetAnotherBusWrapperBuilder builder)
    {
        IConsumerProcessor firstProcessor = Substitute.For<IConsumerProcessor>();
        firstProcessor.StopAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("First consumer failed to stop.")));
        IConsumerProcessor secondProcessor = Substitute.For<IConsumerProcessor>();
        secondProcessor.StopAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException("Second consumer failed to stop.")));
        builder.Services.AddSingleton(firstProcessor);
        builder.Services.AddSingleton(secondProcessor);
    }

    public async Task RunAsync(LifecycleDriver driver, CancellationToken cancellationToken)
    {
        await driver.StartHostAsync(cancellationToken);
        await driver.StopHostAsync(cancellationToken);
    }
}
