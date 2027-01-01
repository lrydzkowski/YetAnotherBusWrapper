using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

// Sends one order to a queue with MaxDeliveryCount 2. The consumer succeeds, but a scoped service it uses throws
// whenever it is disposed.
// Expect: each of the 2 deliveries logs one error with the exception, the message ID, and the logical entity name, and
// the order ends in the dead-letter queue with reason MaxDeliveryCountExceeded.
internal class T01DisposalAlwaysFails : IConsumerScopeFailuresTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 2;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public int DeliveriesToWaitFor => 2;

    public int DeadLetteredMessagesToWaitFor => 1;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(new DisposalFailurePlan(int.MaxValue));
        services.AddScoped<DisposalFailingDependency>();
    }
}
