using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

// Sends one order to a queue with MaxDeliveryCount 3. The consumer succeeds, but a scoped service it uses throws the
// first time it is disposed.
// Expect: the disposal failure is logged once, the order is delivered a second time, and that delivery completes it.
internal class T02DisposalFailsOnce : IConsumerScopeFailuresTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 3;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public int DeliveriesToWaitFor => 2;

    public int DeadLetteredMessagesToWaitFor => 0;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(new DisposalFailurePlan(1));
        services.AddScoped<DisposalFailingDependency>();
    }
}
