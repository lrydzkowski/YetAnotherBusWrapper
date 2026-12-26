using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data.TestCases;

// Registers a disposable scoped service that the consumer uses directly and through another scoped service, then sends
// two orders.
// Expect: both uses see the same instance within one message, each message gets its own consumer and service instance,
// and the service of the first message is disposed before the second message is consumed.
internal class T01ScopedDependency : IConsumerScopesTestCase
{
    public int TestCaseId => 1;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 3;

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 1, OrderStatus.New),
        new("order-002", 2, OrderStatus.Paid)
    ];

    public int ConsumedMessagesToWaitFor => 2;

    public int DeadLetteredMessagesToWaitFor => 0;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<TrackedDependency>();
        services.AddScoped<TrackedDependencyUser>();
    }
}
