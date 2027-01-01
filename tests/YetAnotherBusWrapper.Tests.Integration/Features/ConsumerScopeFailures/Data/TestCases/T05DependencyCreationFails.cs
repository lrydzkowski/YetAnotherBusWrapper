using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

// Sends one order to a queue with MaxDeliveryCount 2. A scoped service that the consumer uses throws when it is created.
// Expect: each of the 2 deliveries logs one consumer failure and no scope failure, and the order ends in the dead-letter
// queue with reason MaxDeliveryCountExceeded without reaching the consumer.
internal class T05DependencyCreationFails : IConsumerScopeFailuresTestCase
{
    public int TestCaseId => 5;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 2;

    public ConsumerFailurePlan FailurePlan => ConsumerFailurePlan.Never;

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public int DeliveriesToWaitFor => 0;

    public int DeadLetteredMessagesToWaitFor => 1;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<DisposalFailingDependency>(
            _ => throw new InvalidOperationException("The dependency can't be created.")
        );
    }
}
