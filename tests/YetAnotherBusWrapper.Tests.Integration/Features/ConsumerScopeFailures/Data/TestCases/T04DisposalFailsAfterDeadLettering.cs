using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Abstractions;
using YetAnotherBusWrapper.Tests.Integration.Common.Consumers;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopeFailures.Data.TestCases;

// Sends one order to a queue with MaxDeliveryCount 3. The consumer throws DeadLetterException, and a scoped service it
// uses throws when it is disposed.
// Expect: the order is delivered once, the dead-lettering is logged once as a warning, the disposal failure is logged
// once as an error, and the order stays in the dead-letter queue with the reason and description from the exception.
internal class T04DisposalFailsAfterDeadLettering : IConsumerScopeFailuresTestCase
{
    public int TestCaseId => 4;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 3;

    public ConsumerFailurePlan FailurePlan => new(int.MaxValue, FailAsync: FailAsync);

    public OrderPlaced Message => new("order-001", 1, OrderStatus.New);

    public int DeliveriesToWaitFor => 1;

    public int DeadLetteredMessagesToWaitFor => 1;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton(new DisposalFailurePlan(int.MaxValue));
        services.AddScoped<DisposalFailingDependency>();
    }

    private static Task FailAsync(MessageContext context, CancellationToken cancellationToken)
    {
        throw new DeadLetterException("OrderRejected", "The order can't be processed.");
    }
}
