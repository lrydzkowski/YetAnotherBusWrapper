using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data.TestCases;

// Registers the consumer class as a singleton before it is added to the queue, then sends two orders.
// Expect: the registration is kept, so one consumer instance handles both orders, and its service is disposed only
// once, when the host is disposed.
internal class T03SingletonConsumer : IConsumerScopesTestCase
{
    public int TestCaseId => 3;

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
        services.AddSingleton<TrackedDependency>();
        services.AddSingleton<TrackedDependencyUser>();
        services.AddSingleton<ScopeTrackingConsumer>();
    }
}
