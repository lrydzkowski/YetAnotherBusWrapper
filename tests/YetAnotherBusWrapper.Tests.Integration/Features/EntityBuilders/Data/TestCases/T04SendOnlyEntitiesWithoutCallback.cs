using YetAnotherBusWrapper.Tests.Integration.Common.Context;
using YetAnotherBusWrapper.Tests.Integration.Common.Messages;

namespace YetAnotherBusWrapper.Tests.Integration.Features.EntityBuilders.Data.TestCases;

// Registers a send-only queue and a send-only topic with only their message type and logical entity name, in a default
// namespace that creates its entities on startup, then sends one order to each.
// Expect: the queue and the topic are created under their logical entity names with the default options, and both orders
// are sent.
internal class T04SendOnlyEntitiesWithoutCallback : IEntityBuildersTestCase
{
    public int TestCaseId => 4;

    public IReadOnlyList<SentOrder> Orders =>
    [
        new("entity-builders-t004-orders", new OrderPlaced("order-001", 1, OrderStatus.New), 0),
        new("entity-builders-t004-order-events", new OrderPlaced("order-002", 2, OrderStatus.New), 0)
    ];

    public void Register(YetAnotherBusWrapperBuilder builder, TestCaseScope scope)
    {
        builder.AddNamespace()
            .Configure(
                options =>
                {
                    scope.ConfigureNamespace(options);
                    options.CreateOnStartup = true;
                }
            );
        builder.AddQueue<OrderPlaced>("entity-builders-t004-orders");
        builder.AddTopic<OrderPlaced>("entity-builders-t004-order-events");
    }
}
