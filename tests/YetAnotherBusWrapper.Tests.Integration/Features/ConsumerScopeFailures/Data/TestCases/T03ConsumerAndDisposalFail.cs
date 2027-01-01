using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

// Sends one order to a queue with MaxDeliveryCount 1. The consumer throws, and a scoped service it uses throws when it
// is disposed.
// Expect: the consumer failure and the disposal failure are each logged once, and the order ends in the dead-letter
// queue with reason MaxDeliveryCountExceeded.
internal class T03ConsumerAndDisposalFail : IConsumerScopeFailuresTestCase
{
    public int TestCaseId => 3;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 1;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Always;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public int DeliveriesToWaitFor => 1;

    public int DeadLetteredMessagesToWaitFor => 1;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(new DisposalFailurePlan(int.MaxValue));
        services.AddScoped<DisposalFailingDependency>();
    }
}
