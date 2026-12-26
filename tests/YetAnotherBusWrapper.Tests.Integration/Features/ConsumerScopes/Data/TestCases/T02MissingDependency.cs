using Microsoft.Extensions.DependencyInjection;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.ConsumerScopes.Data.TestCases;

// Registers a consumer without the services its constructor needs and sends one order to a queue with MaxDeliveryCount
// 3.
// Expect: the host starts, each of the 3 deliveries is logged as a consumer failure, and the order ends in the
// dead-letter queue with reason MaxDeliveryCountExceeded.
internal class T02MissingDependency : IConsumerScopesTestCase
{
    public int TestCaseId => 2;

    public string QueueLogicalName => "orders";

    public int MaxDeliveryCount => 3;

    public IReadOnlyList<OrderPlaced> Messages =>
    [
        new("order-001", 1, OrderStatus.New)
    ];

    public int ConsumedMessagesToWaitFor => 0;

    public int DeadLetteredMessagesToWaitFor => 1;

    public void ConfigureServices(IServiceCollection services)
    {
    }
}
